namespace QueueFlow.Model
{
    public static class Roles
    {
        public const string User = "USER";
        public const string Admin = "ADMIN";
    }

    public static class TicketStatus
    {
        public const string Waiting = "WAITING";
        public const string Called = "CALLED";
        public const string Completed = "COMPLETED";
        public const string Cancelled = "CANCELLED";
        public const string Skipped = "SKIPPED";   // korisnik se nije pojavio
    }
}