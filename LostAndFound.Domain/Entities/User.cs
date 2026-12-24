
namespace LostAndFound.Domain.Entities;

public class User
{
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsAdmin { get; set; }

    public ICollection<LostItem> LostItems { get; set; } = new List<LostItem>();

    public ICollection<FoundItem> FoundItems { get; set; } = new List<FoundItem>();

    public ICollection<Claim> Claims { get; set; } = new List<Claim>();
}

