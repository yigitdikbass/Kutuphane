using System.ComponentModel.DataAnnotations;

namespace Core.DTOs;

public class LoanCreateDto
{
    [Required(ErrorMessage = "Öğrenci seçimi zorunludur.")]
    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir öğrenci seçilmelidir.")]
    public int StudentId { get; set; }

    [Required(ErrorMessage = "Kitap seçimi zorunludur.")]
    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir kitap seçilmelidir.")]
    public int BookId { get; set; }

    [Required(ErrorMessage = "Teslim tarihi zorunludur.")]
    public DateTime DueDate { get; set; }
}