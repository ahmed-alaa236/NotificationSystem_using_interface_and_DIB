using NotificationSystem.Api.Interfaces;
using NotificationSystem.Api.Models;

namespace NotificationSystem.Api.Services;

public class EmailNotifier : INotifier
{
    public NotificationChannel Channel => NotificationChannel.Email;

    public void Send(string message)
    {
        Console.WriteLine($"Email: {message}");
    }
}