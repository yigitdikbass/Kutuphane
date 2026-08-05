namespace Core.Entities; // Projendeki namespace yapısına göre düzenleyebilirsin

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // Bir kategoride birden fazla kitap bulunabilir
    public ICollection<Book> Books { get; set; } = new List<Book>();
}