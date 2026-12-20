namespace QueueFlow.Services
{
    // svi Redis kljucevi 
    public static class RedisKeys
    {
        // brojaci za generisanje ID-jeva
        public const string UserCounter = "next:user:id";
        public const string ServiceCounter = "next:service:id";
        public const string TicketCounter = "next:ticket:id";

        // Hash: user:{id}
        public static string User(string id) { return "user:" + id; }

        // String: user:email:{email} -> id korisnika
        public static string UserByEmail(string email) { return "user:email:" + email.Trim().ToLower(); }

        // String sa isticanjem: session:{token} -> id korisnika
        public static string Session(string token) { return "session:" + token; }

        public static string Service(string id) { return "service:" + id; }

        public const string ServiceIds = "services";

        // brojac tiketa unutar jedne usluge (da dobijemo Q-001, Q-002...)
        public static string ServiceTicketCounter(string serviceId) { return "service:" + serviceId + ":ticket.counter"; }

        // Hash: ticket:{id}
        public static string Ticket(string id) { return "ticket:" + id; }

        public static string Queue(string serviceId) { return "queue:" + serviceId; }

        public static string UserTickets(string userId) { return "user:" + userId + ":tickets"; }

        public const string History = "tickets:history";

        // Pub/Sub kanal
        public const string Channel = "queue:updates";
    }
}