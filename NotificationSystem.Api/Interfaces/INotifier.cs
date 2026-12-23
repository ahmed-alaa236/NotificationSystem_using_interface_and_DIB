using NotificationSystem.Api.Models;

namespace NotificationSystem.Api.Interfaces;

public interface INotifier
{
    NotificationChannel Channel { get; }

    void Send(string message);
}
