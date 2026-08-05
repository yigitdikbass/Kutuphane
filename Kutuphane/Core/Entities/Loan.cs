namespace Core.Entities;

public class Loan
{
    public int Id { get; set; }
    public int BookId { get; set; } 
    public int StudentId { get; set; }
    public DateTime LoanDate { get; set; } = DateTime.Now;
    public DateTime? ReturnDate { get; set; }
    public DateTime? DueDate { get; set; }
}