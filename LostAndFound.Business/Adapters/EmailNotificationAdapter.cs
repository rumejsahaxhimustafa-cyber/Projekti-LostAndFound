
namespace LostAndFound.Business.Adapters;

public class EmailNotificationAdapter : INotificationService
{
    public Task SendNotificationAsync(
        string recipient,
        string subject,
        string message)
    {
        Console.WriteLine("Email Notification");
        Console.WriteLine($"To: {recipient}");
        Console.WriteLine($"Subject: {subject}");
        Console.WriteLine($"Message: {message}");

        return Task.CompletedTask;
    }
}
