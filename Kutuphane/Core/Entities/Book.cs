namespace Core.Entities;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsAvailable { get; set; } = true;

    // Görsel dosyasýnýn sunucudaki yolu (Örn: /images/books/guid-adi.jpg)
    public string? ImageUrl { get; set; }

    public int Stock { get; set; } // Yeni Eklenen Stok Alaný
    // Loan iliþkisi
    public List<Loan> Loans { get; set; } = new();
    public int? CategoryId { get; set; }
    public Category? Category { get; set; }
    public string Content { get; set; } // Wattpad tarzý metin veya hikaye içeriði
}