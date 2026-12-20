using QueueFlow.Model;
using ServiceStack.Redis;

namespace QueueFlow.Services
{
    public class TicketRepository
    {
        private readonly IRedisClientsManager _redisManager;
        private readonly ServiceRepository _services;
        private readonly AuthService _auth;

        public TicketRepository(IRedisClientsManager redisManager, ServiceRepository services, AuthService auth)
        {
            _redisManager = redisManager;
            _services = services;
            _auth = auth;
        }

        // Score u Sorted Set-u: sto je manji, to je tiket ranije na redu.
        // medju tiketima istog prioriteta redosled je po broju tiketa (FIFO).
        private double CalculateScore(Ticket ticket)
        {
            return ticket.Number - ticket.Priority * 1000000.0;
        }

        private long Now()
        {
            return DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        }

        public Ticket Create(string userId, Service service)
        {
            using var redis = _redisManager.GetClient();

            var ticket = new Ticket();
            ticket.Id = redis.IncrementValue(RedisKeys.TicketCounter).ToString();
            ticket.Number = (int)redis.IncrementValue(RedisKeys.ServiceTicketCounter(service.Id));
            ticket.Code = "Q-" + ticket.Number.ToString("000");
            ticket.UserId = userId;
            ticket.ServiceId = service.Id;
            ticket.CreatedAt = DateTime.UtcNow.ToString("o");
            ticket.CalledAt = "";
            ticket.Status = TicketStatus.Waiting;
            ticket.Priority = 0;

            redis.SetRangeInHash(RedisKeys.Ticket(ticket.Id), ticket.ToHash());

            // tiket ulazi u red cekanja te usluge (Sorted Set)
            redis.AddItemToSortedSet(RedisKeys.Queue(service.Id), ticket.Id, CalculateScore(ticket));

            // istorija tiketa korisnika (Sorted Set po vremenu)
            redis.AddItemToSortedSet(RedisKeys.UserTickets(userId), ticket.Id, Now());

            redis.PublishMessage(RedisKeys.Channel, service.Id);
            return ticket;
        }

        public Ticket GetById(string id)
        {
            using var redis = _redisManager.GetClient();
            return Ticket.FromHash(redis.GetAllEntriesFromHash(RedisKeys.Ticket(id)));
        }

        // pozicija u redu (1 = sledeci), 0 ako tiket nije u redu
        public int GetPosition(Ticket ticket)
        {
            if (ticket.Status != TicketStatus.Waiting)
                return 0;

            using var redis = _redisManager.GetClient();
            long rank = redis.GetItemIndexInSortedSet(RedisKeys.Queue(ticket.ServiceId), ticket.Id);
            return (int)rank + 1;   // rank je -1 ako ga nema, pa ce ispasti 0
        }

        // sve sto korisnik vidi na ekranu za tiket
        public object GetInfo(Ticket ticket)
        {
            var service = _services.GetById(ticket.ServiceId);
            int position = GetPosition(ticket);
            int avgMinutes = service != null ? service.AvgMinutes : 5;

            return new
            {
                ticket = ticket,
                serviceName = service != null ? service.Name : "(usluga obrisana)",
                currentCode = service != null ? service.CurrentCode : "",
                position = position,
                estimatedMinutes = position * avgMinutes
            };
        }

        public List<Ticket> GetUserTickets(string userId)
        {
            using var redis = _redisManager.GetClient();

            // najnoviji tiketi prvi
            var ids = redis.GetRangeFromSortedSetDesc(RedisKeys.UserTickets(userId), 0, -1);
            var result = new List<Ticket>();

            foreach (string id in ids)
            {
                var ticket = Ticket.FromHash(redis.GetAllEntriesFromHash(RedisKeys.Ticket(id)));
                if (ticket != null)
                    result.Add(ticket);
            }

            return result;
        }

        // aktivan tiket (WAITING ili CALLED) korisnika za datu uslugu
        public Ticket GetActiveTicket(string userId, string serviceId)
        {
            foreach (var ticket in GetUserTickets(userId))
            {
                if (ticket.ServiceId == serviceId &&
                    (ticket.Status == TicketStatus.Waiting || ticket.Status == TicketStatus.Called))
                {
                    return ticket;
                }
            }
            return null;
        }

        // lista korisnika koji cekaju u jednom redu (za admina)
        public List<object> GetWaitingList(string serviceId)
        {
            using var redis = _redisManager.GetClient();

            var ids = redis.GetRangeFromSortedSet(RedisKeys.Queue(serviceId), 0, -1);
            var result = new List<object>();
            int position = 1;

            foreach (string id in ids)
            {
                var ticket = Ticket.FromHash(redis.GetAllEntriesFromHash(RedisKeys.Ticket(id)));
                if (ticket == null)
                    continue;

                var user = _auth.GetUserById(ticket.UserId);
                result.Add(new
                {
                    position = position,
                    ticket = ticket,
                    userName = user != null ? user.Name : "(obrisan korisnik)"
                });
                position++;
            }

            return result;
        }

        // poslednjih count zavrsenih/otkazanih/preskocenih tiketa
        public List<object> GetHistory(int count)
        {
            using var redis = _redisManager.GetClient();

            var ids = redis.GetRangeFromSortedSetDesc(RedisKeys.History, 0, count - 1);
            var result = new List<object>();

            foreach (string id in ids)
            {
                var ticket = Ticket.FromHash(redis.GetAllEntriesFromHash(RedisKeys.Ticket(id)));
                if (ticket == null)
                    continue;

                var user = _auth.GetUserById(ticket.UserId);
                var service = _services.GetById(ticket.ServiceId);
                result.Add(new
                {
                    ticket = ticket,
                    serviceName = service != null ? service.Name : "(usluga obrisana)",
                    userName = user != null ? user.Name : "(obrisan korisnik)"
                });
            }

            return result;
        }


        // korisnik otkazuje tiket - ne brisemo ga, samo menjamo status (zbog istorije)
        public void Cancel(Ticket ticket)
        {
            using var redis = _redisManager.GetClient();

            redis.RemoveItemFromSortedSet(RedisKeys.Queue(ticket.ServiceId), ticket.Id);
            redis.SetEntryInHash(RedisKeys.Ticket(ticket.Id), "status", TicketStatus.Cancelled);
            redis.AddItemToSortedSet(RedisKeys.History, ticket.Id, Now());

            redis.PublishMessage(RedisKeys.Channel, ticket.ServiceId);
        }

        // admin poziva sledeceg - uzima tiket sa najmanjim score-om iz Sorted Set-a
        public Ticket CallNext(string serviceId)
        {
            using var redis = _redisManager.GetClient();

            // ZPOPMIN - uzima i uklanja clana sa najmanjim score-om u jednoj operaciji
            string ticketId = redis.PopItemWithLowestScoreFromSortedSet(RedisKeys.Queue(serviceId));
            if (string.IsNullOrEmpty(ticketId))
                return null;

            var ticket = Ticket.FromHash(redis.GetAllEntriesFromHash(RedisKeys.Ticket(ticketId)));
            if (ticket == null)
                return null;

            ticket.Status = TicketStatus.Called;
            ticket.CalledAt = DateTime.UtcNow.ToString("o");

            redis.SetEntryInHash(RedisKeys.Ticket(ticket.Id), "status", ticket.Status);
            redis.SetEntryInHash(RedisKeys.Ticket(ticket.Id), "calledAt", ticket.CalledAt);

            // zapamtimo koji se tiket trenutno obradjuje
            redis.SetEntryInHash(RedisKeys.Service(serviceId), "currentTicketId", ticket.Id);
            redis.SetEntryInHash(RedisKeys.Service(serviceId), "currentCode", ticket.Code);

            redis.PublishMessage(RedisKeys.Channel, serviceId);
            return ticket;
        }

        public void Complete(Ticket ticket)
        {
            FinishCalledTicket(ticket, TicketStatus.Completed);
        }

        public void Skip(Ticket ticket)
        {
            FinishCalledTicket(ticket, TicketStatus.Skipped);
        }

        private void FinishCalledTicket(Ticket ticket, string newStatus)
        {
            using var redis = _redisManager.GetClient();

            redis.SetEntryInHash(RedisKeys.Ticket(ticket.Id), "status", newStatus);
            redis.AddItemToSortedSet(RedisKeys.History, ticket.Id, Now());

            // usluga vise nema aktivnog tiketa
            redis.SetEntryInHash(RedisKeys.Service(ticket.ServiceId), "currentTicketId", "");
            redis.SetEntryInHash(RedisKeys.Service(ticket.ServiceId), "currentCode", "");

            redis.PublishMessage(RedisKeys.Channel, ticket.ServiceId);
        }

        // promena prioriteta - ZADD sa istim clanom samo azurira score
        public void SetPriority(Ticket ticket, int priority)
        {
            using var redis = _redisManager.GetClient();

            ticket.Priority = priority;
            redis.SetEntryInHash(RedisKeys.Ticket(ticket.Id), "priority", priority.ToString());
            redis.AddItemToSortedSet(RedisKeys.Queue(ticket.ServiceId), ticket.Id, CalculateScore(ticket));

            redis.PublishMessage(RedisKeys.Channel, ticket.ServiceId);
        }
    }
}