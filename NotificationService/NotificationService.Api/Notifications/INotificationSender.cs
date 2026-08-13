namespace NotificationService.Api.Notifications
{
    public interface INotificationSender
    {
        Task SendAsync(string message, CancellationToken cancellationToken = default);
    }
}
