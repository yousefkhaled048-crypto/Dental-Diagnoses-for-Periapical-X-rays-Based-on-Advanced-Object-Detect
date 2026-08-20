using Microsoft.AspNetCore.SignalR;

namespace GraduationProject.Api.SignalR
{
    public class ChattService : IChattService
    {
        private readonly IHubContext<ChatHub> hub;

        public ChattService(IHubContext<ChatHub> hub)
        {
            this.hub = hub;
        }

        public async Task SendMessageAsync(int conversationId, object message)
        {
            await hub.Clients
                .Group(conversationId.ToString())
                .SendAsync("ReceiveMessage", message);
        }
    }
}
