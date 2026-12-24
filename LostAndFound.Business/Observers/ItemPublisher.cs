
using LostAndFound.Business.DTOs;

namespace LostAndFound.Business.Observers;

public class ItemPublisher
{
    private readonly List<IItemObserver> _observers = new();

    public void Attach(IItemObserver observer)
    {
        _observers.Add(observer);
    }

    public void Detach(IItemObserver observer)
    {
        _observers.Remove(observer);
    }

    public async Task NotifyAsync(FoundItemDto item)
    {
        foreach (var observer in _observers)
        {
            await observer.OnItemPublishedAsync(item);
        }
    }
}
