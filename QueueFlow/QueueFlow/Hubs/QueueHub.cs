using Microsoft.AspNetCore.SignalR;

namespace QueueFlow.Hubs
{
    // klijent (React) se prijavljuje na grupu usluge koju prati
    public class QueueHub : Hub
    {
        public async Task JoinService(string serviceId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, "service-" + serviceId);
        }

        public async Task LeaveService(string serviceId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, "service-" + serviceId);
        }
    }
}