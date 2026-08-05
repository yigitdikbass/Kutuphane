namespace Core.Entities;

public class Purchase
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public Book Book { get; set; } = null!;
    public int Quantity { get; set; }        // Alınan adet (Stok girişi)
    public decimal UnitPrice { get; set; }   // Birim fiyatı
    public string Supplier { get; set; } = string.Empty;     // Tedarikçi
    public DateTime PurchaseDate { get; set; } = DateTime.Now; // Alım tarihi
}