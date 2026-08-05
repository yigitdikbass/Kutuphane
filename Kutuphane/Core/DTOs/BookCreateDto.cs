using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Core.DTOs;

public class BookCreateDto
{
    [Required(ErrorMessage = "Kitap başlığı zorunludur.")]
    [StringLength(200, MinimumLength = 1, ErrorMessage = "Başlık 1-200 karakter arasında olmalıdır.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yazar ismi zorunludur.")]
    [StringLength(100, ErrorMessage = "Yazar ismi en fazla 100 karakter olabilir.")]
    public string Author { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Açıklama en fazla 1000 karakter olabilir.")]
    public string? Description { get; set; }

    public bool IsAvailable { get; set; } = true;

    // 👈 1. Stok alanı eklendi
    public int Stock { get; set; }

    // 👈 2. IFormFile kaldırıldı, yerine Base64 metnini tutacak string alan eklendi
    public string? ImageUrl { get; set; }
    public int CategoryId { get; set; }
    public IFormFile? ContentFile { get; set; } // 👈 Adminin yükleyeceği TXT dosyası buradan gelecek
}