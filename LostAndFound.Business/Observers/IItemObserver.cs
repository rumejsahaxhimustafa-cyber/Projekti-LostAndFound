
using LostAndFound.Business.DTOs;

namespace LostAndFound.Business.Observers;

public interface IItemObserver
{
    Task OnItemPublishedAsync(FoundItemDto item);
}
