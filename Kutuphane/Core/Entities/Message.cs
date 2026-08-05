using System.ComponentModel.DataAnnotations.Schema; // Bu kütüphaneyi eklemeyi unutma

[Table("Messages")] // Veritabanındaki gerçek tablo adını buraya yazıyoruz
public class Message
{
    public int Id { get; set; }
    public string SenderEmail { get; set; }
    public string ReceiverEmail { get; set; }
    public string MessageText { get; set; }
    public DateTime SendDate { get; set; }
}