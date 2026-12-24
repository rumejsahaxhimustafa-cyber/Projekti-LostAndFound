
namespace LostAndFound.Business.Adapters;

public class SmsNotificationAdapter : INotificationService
{
    public Task SendNotificationAsync(
        string recipient,
        string subject,
        string message)
    {
        Console.WriteLine("SMS Notification");
        Console.WriteLine($"Phone: {recipient}");
        Console.WriteLine($"Message: {message}");

        return Task.CompletedTask;
    }
}
