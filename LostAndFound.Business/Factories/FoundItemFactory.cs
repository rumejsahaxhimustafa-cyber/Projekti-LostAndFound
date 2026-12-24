
using LostAndFound.Domain.Entities;

namespace LostAndFound.Business.Factories;

public class FoundItemFactory : ItemFactory<FoundItem>
{
    protected override FoundItem CreateSpecificItem(
        string title,
        string description,
        string location,
        string imageUrl,
        DateTime itemDate,
        int userId,
        int categoryId)
    {
        return new FoundItem
        {
            Title = title,
            Description = description,
            FoundDate = itemDate,
            Location = location,
            ImageUrl = imageUrl,
            Status = "Available",
            UserId = userId,
            CategoryId = categoryId
        };
    }
}
