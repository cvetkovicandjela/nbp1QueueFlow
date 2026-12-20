using System.Security.Cryptography;
using QueueFlow.Model;
using ServiceStack.Redis;

namespace QueueFlow.Services
{
    public class AuthService
    {
        private readonly IRedisClientsManager _redisManager;
        public AuthService(IRedisClientsManager redisManager)
        {
            _redisManager = redisManager;
        }

        public bool EmailExists(string email)
        {
            using var redis = _redisManager.GetClient();
            return redis.ContainsKey(RedisKeys.UserByEmail(email));
        }

        // kreira korisnika, vraca null ako email vec postoji
        public User CreateUser(string name, string email, string password, string role)
        {
            using var redis = _redisManager.GetClient();
            string id = redis.IncrementValue(RedisKeys.UserCounter).ToString();
            // rezervisemo email, ako je zauzet SetValueIfNotExists vraca false
            if (!redis.SetValueIfNotExists(RedisKeys.UserByEmail(email), id))
                return null;
            string salt = Convert.ToBase64String(RandomNumberGenerator.GetBytes(16));
            var user = new User
            {
                Id = id,
                Name = name,
                Email = email.Trim().ToLower(),
                Salt = salt,
                PasswordHash = HashPassword(password, salt),
                Role = role
            };
            redis.SetRangeInHash(RedisKeys.User(id), user.ToHash());
            return user;
        }

        private string HashPassword(string password, string salt)
        {
            byte[] saltBytes = Convert.FromBase64String(salt);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, saltBytes, 100000, HashAlgorithmName.SHA256, 32);
            return Convert.ToBase64String(hash);
        }

        public User GetUserById(string id)
        {
            using var redis = _redisManager.GetClient();
            return User.FromHash(redis.GetAllEntriesFromHash(RedisKeys.User(id)));
        }

        // vraca token ako su podaci tacni, inace null
        public string Login(string email, string password, out User user)
        {
            user = null;
            using var redis = _redisManager.GetClient();
            string userId = redis.GetValue(RedisKeys.UserByEmail(email));
            if (string.IsNullOrEmpty(userId))
                return null;
            user = User.FromHash(redis.GetAllEntriesFromHash(RedisKeys.User(userId)));
            if (user == null || HashPassword(password, user.Salt) != user.PasswordHash)
            {
                user = null;
                return null;
            }

            // sesija se cuva u Redis-u i automatski istice posle 8 sati
            string token = Guid.NewGuid().ToString("N");
            redis.SetValue(RedisKeys.Session(token), user.Id, TimeSpan.FromHours(8));
            return token;
        }

        public void Logout(string token)
        {
            using var redis = _redisManager.GetClient();
            redis.Remove(RedisKeys.Session(token));
        }

        // cita token iz headera: Authorization: Bearer <token>
        public string GetToken(HttpRequest request)
        {
            string header = request.Headers["Authorization"];
            if (string.IsNullOrEmpty(header) || !header.StartsWith("Bearer "))
                return null;

            return header.Substring(7).Trim();
        }

        // vraca trenutno ulogovanog korisnika ili null
        public User GetCurrentUser(HttpRequest request)
        {
            string token = GetToken(request);
            if (token == null)
                return null;
            using var redis = _redisManager.GetClient();
            string userId = redis.GetValue(RedisKeys.Session(token));
            if (string.IsNullOrEmpty(userId))
                return null;

            return User.FromHash(redis.GetAllEntriesFromHash(RedisKeys.User(userId)));
        }

        public void UpdateName(string userId, string name)
        {
            using var redis = _redisManager.GetClient();
            redis.SetEntryInHash(RedisKeys.User(userId), "name", name);
        }

        public void DeleteUser(User user, string token)
        {
            using var redis = _redisManager.GetClient();
            redis.Remove(RedisKeys.User(user.Id));
            redis.Remove(RedisKeys.UserByEmail(user.Email));
            if (token != null)
                redis.Remove(RedisKeys.Session(token));
        }
    }
}