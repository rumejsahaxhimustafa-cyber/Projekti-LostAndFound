
namespace LostAndFound.Business.Adapters;

public interface INotificationService
{
    Task SendNotificationAsync(
        string recipient,
        string subject,
        string message);
}
