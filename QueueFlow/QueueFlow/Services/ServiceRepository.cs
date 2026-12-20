using QueueFlow.Model;
using ServiceStack.Redis;

namespace QueueFlow.Services
{
    public class ServiceRepository
    {
        private readonly IRedisClientsManager _redisManager;
        public ServiceRepository(IRedisClientsManager redisManager)
        {
            _redisManager = redisManager;
        }

        public List<Service> GetAll()
        {
            using var redis = _redisManager.GetClient();

            var ids = redis.GetAllItemsFromSet(RedisKeys.ServiceIds);
            var result = new List<Service>();

            foreach (string id in ids)
            {
                var service = Service.FromHash(redis.GetAllEntriesFromHash(RedisKeys.Service(id)));
                if (service != null)
                    result.Add(service);
            }

            return result.OrderBy(s => int.Parse(s.Id)).ToList();
        }

        public Service GetById(string id)
        {
            using var redis = _redisManager.GetClient();
            return Service.FromHash(redis.GetAllEntriesFromHash(RedisKeys.Service(id)));
        }

        public Service Create(Service service)
        {
            using var redis = _redisManager.GetClient();

            service.Id = redis.IncrementValue(RedisKeys.ServiceCounter).ToString();
            redis.SetRangeInHash(RedisKeys.Service(service.Id), service.ToHash());
            redis.AddItemToSet(RedisKeys.ServiceIds, service.Id);

            return service;
        }

        public Service Update(string id, ServiceRequest data)
        {
            var service = GetById(id);
            if (service == null)
                return null;

            service.Name = data.Name;
            service.Description = data.Description;
            service.AvgMinutes = data.AvgMinutes > 0 ? data.AvgMinutes : 5;
            service.IsActive = data.IsActive;

            using var redis = _redisManager.GetClient();
            redis.SetRangeInHash(RedisKeys.Service(id), service.ToHash());

            return service;
        }

        public void Delete(string id)
        {
            using var redis = _redisManager.GetClient();
            redis.Remove(RedisKeys.Service(id));
            redis.Remove(RedisKeys.Queue(id));
            redis.Remove(RedisKeys.ServiceTicketCounter(id));
            redis.RemoveItemFromSet(RedisKeys.ServiceIds, id);
        }

        // broj korisnika koji cekaju 
        public int GetWaitingCount(string id)
        {
            using var redis = _redisManager.GetClient();
            return (int)redis.GetSortedSetCount(RedisKeys.Queue(id));
        }
    }
}
