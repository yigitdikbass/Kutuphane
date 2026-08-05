using System.ComponentModel.DataAnnotations;

namespace Core.DTOs;

public class BookUpdateDto
{
    [Required]
    public int Id { get; set; }

    [Required(ErrorMessage = "Kitap başlığı zorunludur.")]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yazar ismi zorunludur.")]
    [StringLength(100)]
    public string Author { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    public int Stock { get; set; }
    public bool IsAvailable { get; set; }

    // Base64 görsel string verisini alan alan
    public string? ImageUrl { get; set; }
    public int CategoryId { get; set; }
}