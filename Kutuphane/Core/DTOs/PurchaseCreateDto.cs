using System.ComponentModel.DataAnnotations;

namespace Core.DTOs;

public class PurchaseCreateDto
{
    [Required(ErrorMessage = "Kitap seçimi zorunludur.")]
    public int BookId { get; set; }

    [Required(ErrorMessage = "Adet zorunludur.")]
    [Range(1, int.MaxValue, ErrorMessage = "Adet en az 1 olmalıdır.")]
    public int Quantity { get; set; }

    [Required(ErrorMessage = "Birim fiyat zorunludur.")]
    public decimal UnitPrice { get; set; }

    [Required(ErrorMessage = "Tedarikçi bilgisi zorunludur.")]
    public string Supplier { get; set; } = string.Empty;
}