using System.ComponentModel.DataAnnotations;

namespace Core.Entities;

public class User
{
    public int Id { get; set; }
    [MaxLength(256)]
    public string Email { get; set; }
    public byte[] PasswordHash { get; set; }
    public byte[] PasswordSalt { get; set; }
    public string Role { get; set; } = "Student"; 
}