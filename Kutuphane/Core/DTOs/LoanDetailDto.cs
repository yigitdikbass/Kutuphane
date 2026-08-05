namespace Core.DTOs;

public class LoanDetailDto
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public string BookTitle { get; set; }
    public int StudentId { get; set; }
    public string StudentFullName { get; set; }
    public DateTime LoanDate { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public bool IsReturned { get; set; }
    public string Content { get; set; } // 👈 Yeni eklenen dijital içerik alanı
}