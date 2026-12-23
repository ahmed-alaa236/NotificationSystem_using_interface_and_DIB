using NotificationSystem.Api.Interfaces;
using NotificationSystem.Api.Models;

namespace NotificationSystem.Api.Services;

public class SmsNotifier : INotifier
{
    public NotificationChannel Channel => NotificationChannel.Sms;

    public void Send(string message)
    {
        Console.WriteLine($"SMS: {message}");
    }
}
