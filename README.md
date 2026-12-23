# NotificationSystem

A simple ASP.NET Core Web API project demonstrating **Interfaces, Polymorphism, Dependency Injection (DI), and the Dependency Inversion Principle (DIP)** in C#.

## Project Overview

NotificationSystem is a learning project that demonstrates how to build a loosely coupled notification system using interfaces and dependency injection.

The application supports two notification implementations:

- `EmailNotifier`
- `SmsNotifier`

Both implementations are registered in the dependency injection container. `NotificationService` depends on the `INotifier` abstraction rather than a concrete implementation.

## Technologies Used

- C#
- .NET 10
- ASP.NET Core Web API
- Dependency Injection
- REST API

## Project Structure

```text
NotificationSystem/
|
|-- NotificationSystem.slnx
|-- README.md
|
|-- NotificationSystem.Api/
    |-- Interfaces/
    |   |-- INotifier.cs
    |
    |-- Models/
    |   |-- NotificationChannel.cs
    |   |-- NotificationRequest.cs
    |
    |-- Services/
    |   |-- EmailNotifier.cs
    |   |-- SmsNotifier.cs
    |   |-- NotificationService.cs
    |
    |-- Program.cs
    |-- appsettings.json
    |-- NotificationSystem.Api.csproj
```

## Concepts Learned

### 1. Interfaces

Created an `INotifier` interface that defines a common contract for notification services.

### 2. Polymorphism

Implemented the same interface using two different classes:

- `EmailNotifier`
- `SmsNotifier`

Each implementation provides its own version of the `Send()` method.

### 3. Loose Coupling

`NotificationService` depends on the `INotifier` abstraction instead of a concrete implementation.

### 4. Dependency Inversion Principle (DIP)

High-level business logic depends on abstractions rather than concrete implementations.

### 5. Dependency Injection (DI)
`NotificationService` receives all `INotifier` implementations through constructor injection and selects one by its channel.

### 6. DI Container

Registered services in `Program.cs` using ASP.NET Core's built-in dependency injection container.

### 7. Service Logic
`NotificationService` validates the request, trims the message, and dispatches it to the notifier for the requested channel.

### 8. ASP.NET Core Minimal APIs

Created an API endpoint to trigger the notification service.

## How It Works

The application follows this flow:

```text
HTTP Request
     |
     v
API Endpoint
     |
     v
NotificationService
     |
     v
INotifier Interface
     |
     v
EmailNotifier / SmsNotifier
     |
     v
Send Notification
```

The `NotificationService` does not know which notification implementation is being used. It only depends on the `INotifier` interface.

## Dependency Injection Configuration

`Program.cs` currently registers both implementations:

```csharp
builder.Services.AddSingleton<INotifier, EmailNotifier>();
builder.Services.AddSingleton<INotifier, SmsNotifier>();
builder.Services.AddSingleton<NotificationService>();
```

`NotificationService` receives both implementations as `IEnumerable<INotifier>`, then routes each request to the requested channel.

## API Endpoint

| Method | Endpoint | Description |
| --- | --- | --- |
| POST | `/api/notifications` | Sends an email or SMS notification |

### Example Request

```http
POST /api/notifications
Content-Type: application/json

{
  "channel": "Sms",
  "message": "Hello"
}
```

Use `"Email"` or `"Sms"` as the channel. Both channel and message are required.

### Example Response

```json
{
  "message": "Notification sent successfully",
  "channel": "Sms"
}
```

### Expected Console Output

For the SMS request above:

```text
SMS: Hello
```

For an email request:

```text
Email: Hello
```

## How to Run the Project

### 1. Clone the Repository

```bash
git clone https://github.com/ahmed-alaa236/NotificationSystem_using_interface_and_DIB.git
```

### 2. Navigate to the Project Folder

```bash
cd NotificationSystem_using_interface_and_DIB
```

### 3. Build the Solution

```bash
dotnet build
```

### 4. Run the API

```bash
dotnet run --project NotificationSystem.Api
```

### 5. Test the Endpoint

Send a POST request using Postman:

```http
POST http://localhost:YOUR_PORT/api/notifications
Content-Type: application/json

{
  "channel": "Email",
  "message": "Hello"
}
```

Replace `YOUR_PORT` with the HTTP port shown in the application output.

## Project Goals

The main goal of this project is to understand how interfaces and dependency injection help create flexible, maintainable, and loosely coupled applications in ASP.NET Core.

---

**Status:** Learning Project — Track 2: Interfaces & Dependency Injection.
