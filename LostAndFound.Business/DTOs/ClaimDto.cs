
using System.ComponentModel.DataAnnotations;

namespace LostAndFound.Business.DTOs;

public class ClaimDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Mesazhi është i detyrueshëm.")]
    [StringLength(1000, MinimumLength = 10, ErrorMessage = "Mesazhi duhet të ketë 10 deri në 1000 karaktere.")]
    public string Message { get; set; } = string.Empty;

    public DateTime ClaimDate { get; set; }

    public string? Status { get; set; }

    public int UserId { get; set; }

    public string? UserName { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Objekti i zgjedhur nuk është valid.")]
    public int FoundItemId { get; set; }

    public string? FoundItemTitle { get; set; }
}
