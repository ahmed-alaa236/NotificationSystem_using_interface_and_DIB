using NotificationSystem.Api.Interfaces;
namespace NotificationSystem.Api.Services;

public class SmsNotifier : INotifier
{
    public void Send(string message)
    {
        Console.WriteLine($"SMS: {message}");
    }
}
