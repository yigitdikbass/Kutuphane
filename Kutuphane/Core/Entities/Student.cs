namespace Core.Entities;

public class Student
{
    public int Id { get; set; }
    public int UserId { get; set; } // Auth tablosundaki User ile baðlayan Foreign Key
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public DateTime RegistrationDate { get; set; } = DateTime.Now;
}