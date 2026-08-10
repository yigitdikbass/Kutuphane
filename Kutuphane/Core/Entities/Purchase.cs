using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities;

public class Purchase
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public Book Book { get; set; } = null!;
    public int Quantity { get; set; }        
    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }   

    public string Supplier { get; set; } = string.Empty;    
    public DateTime PurchaseDate { get; set; } = DateTime.Now; 
}