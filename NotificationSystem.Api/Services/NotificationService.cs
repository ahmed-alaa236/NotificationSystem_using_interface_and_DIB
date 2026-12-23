using NotificationSystem.Api.Interfaces;
using NotificationSystem.Api.Models;

namespace NotificationSystem.Api.Services;

public class NotificationService
{
    private readonly IReadOnlyDictionary<NotificationChannel, INotifier> _notifiers;

    public NotificationService(IEnumerable<INotifier> notifiers)
    {
        _notifiers = notifiers.ToDictionary(notifier => notifier.Channel);
    }

    public void SendNotification(NotificationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.Channel is null)
        {
            throw new ArgumentException("Notification channel is required.", nameof(request));
        }

        if (string.IsNullOrWhiteSpace(request.Message))
        {
            throw new ArgumentException("Message cannot be empty.", nameof(request));
        }

        if (!_notifiers.TryGetValue(request.Channel.Value, out var notifier))
        {
            throw new NotSupportedException($"The {request.Channel.Value} notification channel is not supported.");
        }

        notifier.Send(request.Message.Trim());
    }
}
