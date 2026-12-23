namespace NotificationSystem.Api.Models;

public sealed record NotificationRequest(NotificationChannel? Channel, string? Message);
