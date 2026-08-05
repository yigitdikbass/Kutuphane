using System.ComponentModel.DataAnnotations;

namespace Core.DTOs;

public class StudentCreateDto
{
    [Required(ErrorMessage = "Ýsim zorunludur.")]
    [StringLength(50, ErrorMessage = "Ýsim en fazla 50 karakter olabilir.")]
    public string FirstName { get; set; }

    [Required(ErrorMessage = "Soyisim zorunludur.")]
    [StringLength(50, ErrorMessage = "Soyisim en fazla 50 karakter olabilir.")]
    public string LastName { get; set; }

    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Þifre zorunludur.")]
    public string Password { get; set; } // ?? Frontend'den gelen þifreyi karþýlamak için þart
}