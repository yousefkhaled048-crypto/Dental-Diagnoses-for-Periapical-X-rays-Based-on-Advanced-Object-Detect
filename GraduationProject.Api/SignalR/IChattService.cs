namespace GraduationProject.Api.SignalR
{
    public interface IChattService
    {
        Task SendMessageAsync(int conversationId, object message);
    }
}
