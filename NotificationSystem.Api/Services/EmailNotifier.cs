using NotificationSystem.Api.Interfaces;
namespace NotificationSystem.Api.Services;

public class EmailNotifier : INotifier
{
    public void Send(string message)
    {
        Console.WriteLine($"Email: {message}");
    }
}