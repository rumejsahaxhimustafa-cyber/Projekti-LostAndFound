
namespace LostAndFound.Domain.Entities;

public class ItemCategory
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public ICollection<LostItem> LostItems { get; set; } = new List<LostItem>();

    public ICollection<FoundItem> FoundItems { get; set; } = new List<FoundItem>();
}
