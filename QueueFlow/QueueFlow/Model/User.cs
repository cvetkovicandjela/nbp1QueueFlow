namespace QueueFlow.Model
{
    public class User
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Salt { get; set; }
        public string Role { get; set; }

        // pretvaranje objekta u Redis Hash
        public Dictionary<string, string> ToHash()
        {
            return new Dictionary<string, string>
            {
                { "id", Id },
                { "name", Name },
                { "email", Email },
                { "passwordHash", PasswordHash },
                { "salt", Salt },
                { "role", Role }
            };
        }

        // pretvaranje Redis Hash-a u objekat
        public static User FromHash(Dictionary<string, string> hash)
        {
            if (hash == null || hash.Count == 0)
                return null;

            return new User
            {
                Id = HashHelper.Get(hash, "id"),
                Name = HashHelper.Get(hash, "name"),
                Email = HashHelper.Get(hash, "email"),
                PasswordHash = HashHelper.Get(hash, "passwordHash"),
                Salt = HashHelper.Get(hash, "salt"),
                Role = HashHelper.Get(hash, "role")
            };
        }

        // podaci koje saljemo klijentu 
        public object ToPublic()
        {
            return new { Id, Name, Email, Role };
        }
    }
}