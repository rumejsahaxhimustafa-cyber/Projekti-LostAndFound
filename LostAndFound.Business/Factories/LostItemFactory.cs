
using LostAndFound.Domain.Entities;

namespace LostAndFound.Business.Factories;

public class LostItemFactory : ItemFactory<LostItem>
{
    protected override LostItem CreateSpecificItem(
        string title,
        string description,
        string location,
        string imageUrl,
        DateTime itemDate,
        int userId,
        int categoryId)
    {
        return new LostItem
        {
            Title = title,
            Description = description,
            LostDate = itemDate,
            Location = location,
            ImageUrl = imageUrl,
            Status = "Active",
            UserId = userId,
            CategoryId = categoryId
        };
    }
}
