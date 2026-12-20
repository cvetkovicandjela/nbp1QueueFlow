namespace QueueFlow.Model
{
    public class Service
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int AvgMinutes { get; set; }          // prosecno trajanje obrade jednog korisnika
        public bool IsActive { get; set; }
        public string CurrentTicketId { get; set; }  // tiket koji se trenutno obradjuje
        public string CurrentCode { get; set; }

        public Dictionary<string, string> ToHash()
        {
            return new Dictionary<string, string>
            {
                { "id", Id },
                { "name", Name },
                { "description", Description ?? "" },
                { "avgMinutes", AvgMinutes.ToString() },
                { "isActive", IsActive ? "true" : "false" },
                { "currentTicketId", CurrentTicketId ?? "" },
                { "currentCode", CurrentCode ?? "" }
            };
        }

        public static Service FromHash(Dictionary<string, string> hash)
        {
            if (hash == null || hash.Count == 0)
                return null;

            return new Service
            {
                Id = HashHelper.Get(hash, "id"),
                Name = HashHelper.Get(hash, "name"),
                Description = HashHelper.Get(hash, "description"),
                AvgMinutes = HashHelper.GetInt(hash, "avgMinutes", 5),
                IsActive = HashHelper.Get(hash, "isActive") == "true",
                CurrentTicketId = HashHelper.Get(hash, "currentTicketId"),
                CurrentCode = HashHelper.Get(hash, "currentCode")
            };
        }
    }
}