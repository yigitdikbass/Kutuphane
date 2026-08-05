namespace Core.DTOs;

public class BookDetailDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsAvailable { get; set; }

    // Dinamik Hesaplanan Stok Alanları
    public int TotalPurchased { get; set; }
    public int TotalBorrowed { get; set; }
    public int CurrentStock { get; set; }
    public int CategoryId { get; set; }
}