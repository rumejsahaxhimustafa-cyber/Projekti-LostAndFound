using System.ComponentModel.DataAnnotations;


namespace LostAndFound.Business.DTOs;

public class FoundItemDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Titulli është i detyrueshëm.")]
    [StringLength(120, MinimumLength = 3, ErrorMessage = "Titulli duhet të ketë 3 deri në 120 karaktere.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Përshkrimi është i detyrueshëm.")]
    [StringLength(1500, MinimumLength = 10, ErrorMessage = "Përshkrimi duhet të ketë 10 deri në 1500 karaktere.")]
    public string Description { get; set; } = string.Empty;

    public DateTime FoundDate { get; set; }

    [Required(ErrorMessage = "Lokacioni është i detyrueshëm.")]
    [StringLength(200, ErrorMessage = "Lokacioni nuk mund të ketë më shumë se 200 karaktere.")]
    public string Location { get; set; } = string.Empty;

    public string? ImageUrl { get; set; }

    public string? Status { get; set; }

    public int UserId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Zgjidh një kategori.")]
    public int CategoryId { get; set; }

    public string? CategoryName { get; set; }
}
