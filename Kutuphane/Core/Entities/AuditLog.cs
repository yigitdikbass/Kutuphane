namespace Core.Entities;

public class AuditLog
{
    public int Id { get; set; }
    public string UserEmail { get; set; } = string.Empty; // İşlemi yapan kullanıcının emaili (Token'dan alınacak)
    public string Action { get; set; } = string.Empty;     // Yapılan eylem (Örn: "Kitap eklendi", "Kategori güncellendi")
    public string Details { get; set; } = string.Empty;   // İşlemin detayları (Örn: "Matematik 101 kitabı eklendi")
    public string IpAddress { get; set; } = string.Empty; // İstek atan kullanıcının IP adresi
    public DateTime Timestamp { get; set; } = DateTime.Now; // İşlem tarihi
}