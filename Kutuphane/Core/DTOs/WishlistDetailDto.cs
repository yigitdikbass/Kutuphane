namespace Core.DTOs;

public class WishlistDetailDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public string StudentName { get; set; }
    public string BookTitle { get; set; }
    public string Author { get; set; }
    public DateTime AddedDate { get; set; }
}