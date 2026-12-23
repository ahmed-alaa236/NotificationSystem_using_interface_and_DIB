using System.Text.Json.Serialization;

using NotificationSystem.Api.Interfaces;
using NotificationSystem.Api.Models;
using NotificationSystem.Api.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddSingleton<INotifier, EmailNotifier>();
builder.Services.AddSingleton<INotifier, SmsNotifier>();
builder.Services.AddSingleton<NotificationService>();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.MapPost("/api/notifications", (
    NotificationRequest? request,
    NotificationService notificationService) =>
{
    if (request is null)
    {
        return Results.BadRequest(new { Error = "A notification request is required." });
    }

    try
    {
        notificationService.SendNotification(request);
    }
    catch (ArgumentException exception)
    {
        return Results.BadRequest(new { Error = exception.Message });
    }
    catch (NotSupportedException exception)
    {
        return Results.BadRequest(new { Error = exception.Message });
    }

    return Results.Ok(new
    {
        Message = "Notification sent successfully",
        request.Channel
    });
});

app.Run();
