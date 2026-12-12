using NotificationSystem.Api.Interfaces;
using NotificationSystem.Api.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<INotifier, EmailNotifier>(); // Register EmailNotifier as the implementation of INotifier
builder.Services.AddSingleton<INotifier, SmsNotifier>(); // Register SmsNotifier as the implementation of INotifier
builder.Services.AddSingleton<NotificationService>(); // Register NotificationService

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();


app.MapPost("/api/notifications", (
    string message,
    NotificationService notificationService) =>
{
    notificationService.SendNotification(message);

    return Results.Ok(new
    {
        Message = "Notification sent successfully"
    });
});






app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
