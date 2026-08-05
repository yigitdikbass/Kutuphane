using System.ComponentModel.DataAnnotations;

namespace Core.DTOs;

public class StudentUpdateDto
{
    [Required]
    public int Id { get; set; }

    [Required(ErrorMessage = "İsim zorunludur.")]
    [StringLength(50, ErrorMessage = "İsim en fazla 50 karakter olabilir.")]
    public string FirstName { get; set; }

    [Required(ErrorMessage = "Soyisim zorunludur.")]
    [StringLength(50, ErrorMessage = "Soyisim en fazla 50 karakter olabilir.")]
    public string LastName { get; set; }

    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    public string Email { get; set; }
}