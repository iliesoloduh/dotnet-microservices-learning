namespace NotificationService.Api.Notifications
{
    public class LoggingNotificationSender(ILogger<LoggingNotificationSender> logger) : INotificationSender
    {
        public Task SendAsync(string message, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("Notification: {Message}", message);
            return Task.CompletedTask;
        }
    }
}
