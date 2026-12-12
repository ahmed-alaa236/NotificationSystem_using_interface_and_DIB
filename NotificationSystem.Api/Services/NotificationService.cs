using NotificationSystem.Api.Interfaces;
namespace NotificationSystem.Api.Services;

public class NotificationService
{
    private readonly INotifier _notifier; // field for  Dependency injection of INotifier

    public NotificationService(INotifier notifier) // constructor for Dependency injection of INotifier
    {
        _notifier = notifier;
    }

    public void SendNotification(string message)
    {
        _notifier.Send(message);
    }
}
