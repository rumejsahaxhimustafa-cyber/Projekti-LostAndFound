
using LostAndFound.Business.DTOs;

namespace LostAndFound.Business.Observers;

public class ItemNotificationObserver : IItemObserver
{
    public Task OnItemPublishedAsync(FoundItemDto item)
    {
        Console.WriteLine(
            $"Njoftim: Është publikuar një send i ri: {item.Title}");

        return Task.CompletedTask;
    }
}
