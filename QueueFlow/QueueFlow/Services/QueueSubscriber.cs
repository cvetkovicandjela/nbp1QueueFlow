using Microsoft.AspNetCore.SignalR;
using QueueFlow.Hubs;
using ServiceStack.Redis;

namespace QueueFlow.Services
{
    // Slusa Redis Pub/Sub kanal i svaku poruku prosledjuje klijentima preko SignalR-a
    public class QueueSubscriber : BackgroundService
    {
        private readonly IRedisClientsManager _redisManager;
        private readonly IHubContext<QueueHub> _hub;
        public QueueSubscriber(IRedisClientsManager redisManager, IHubContext<QueueHub> hub)
        {
            _redisManager = redisManager;
            _hub = hub;
        }
        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // Subscribe blokira nit, pa ga pokrecemo u posebnoj pozadinskoj niti
            // IsBackground = true znaci da aplikacija moze da se ugasi i dok ova nit radi
            var thread = new Thread(Listen);
            thread.IsBackground = true;
            thread.Start();

            return Task.CompletedTask;
        }
        private void Listen()
        {
            try
            {
                using var redis = _redisManager.GetClient();
                using var subscription = redis.CreateSubscription();

                // poruka je ID usluge ciji se red promenio
                subscription.OnMessage = (channel, serviceId) =>
                {
                    _hub.Clients.Group("service-" + serviceId).SendAsync("QueueChanged", serviceId);
                };
                subscription.SubscribeToChannels(RedisKeys.Channel);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Greska u Redis Pub/Sub: " + ex.Message);
            }
        }
    }
}