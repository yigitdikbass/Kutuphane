namespace Core.Entities;

public class Wishlist
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public Student? Student { get; set; }

    public string BookTitle { get; set; } // Kitap adı
    public string Author { get; set; }     // Yazar (isteğe bağlı veya 'Belirtilmemiş')
    public DateTime AddedDate { get; set; } = DateTime.Now;
}