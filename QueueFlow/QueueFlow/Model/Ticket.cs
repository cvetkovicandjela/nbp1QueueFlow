namespace QueueFlow.Model
{
    public class Ticket
    {
        public string Id { get; set; }
        public int Number { get; set; }       // redni broj u okviru usluge
        public string Code { get; set; }      
        public string UserId { get; set; }
        public string ServiceId { get; set; }
        public string CreatedAt { get; set; }
        public string CalledAt { get; set; }
        public string Status { get; set; }
        public int Priority { get; set; }     // 0 = obican, 1 = prioritetan

        public Dictionary<string, string> ToHash()
        {
            return new Dictionary<string, string>
            {
                { "id", Id },
                { "number", Number.ToString() },
                { "code", Code },
                { "userId", UserId },
                { "serviceId", ServiceId },
                { "createdAt", CreatedAt },
                { "calledAt", CalledAt ?? "" },
                { "status", Status },
                { "priority", Priority.ToString() }
            };
        }

        public static Ticket FromHash(Dictionary<string, string> hash)
        {
            if (hash == null || hash.Count == 0)
                return null;

            return new Ticket
            {
                Id = HashHelper.Get(hash, "id"),
                Number = HashHelper.GetInt(hash, "number"),
                Code = HashHelper.Get(hash, "code"),
                UserId = HashHelper.Get(hash, "userId"),
                ServiceId = HashHelper.Get(hash, "serviceId"),
                CreatedAt = HashHelper.Get(hash, "createdAt"),
                CalledAt = HashHelper.Get(hash, "calledAt"),
                Status = HashHelper.Get(hash, "status"),
                Priority = HashHelper.GetInt(hash, "priority")
            };
        }
    }
}