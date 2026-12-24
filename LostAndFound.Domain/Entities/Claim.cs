
namespace LostAndFound.Domain.Entities;

public class Claim
{
    public int Id { get; set; }

    public string Message { get; set; } = string.Empty;

    public DateTime ClaimDate { get; set; } = DateTime.UtcNow;

    public string Status { get; set; } = "Pending";

    public int UserId { get; set; }

    public User? User { get; set; }

    public int FoundItemId { get; set; }

    public FoundItem? FoundItem { get; set; }
}
