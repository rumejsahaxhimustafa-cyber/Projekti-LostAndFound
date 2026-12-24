
namespace LostAndFound.Domain.Entities;

public class LostItem
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTime LostDate { get; set; }

    public string Location { get; set; } = string.Empty;

    public string ImageUrl { get; set; } = string.Empty;

    public string Status { get; set; } = "Active";

    public int UserId { get; set; }

    public User? User { get; set; }

    public int CategoryId { get; set; }

    public ItemCategory? Category { get; set; }
}
