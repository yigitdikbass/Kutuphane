namespace Core.DTOs;

// Kafka üzerinden taşınan, henüz DB'ye yazılmamış "ham" audit olayı.
// Producer bunu JSON'a serileştirip topic'e yazar, consumer okuyup DB'ye basar.
public class AuditEvent
{
    public string Action { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public string UserEmail { get; set; } = "System";
    public string IpAddress { get; set; } = "N/A";
    public DateTime OccurredAt { get; set; } = DateTime.UtcNow;
}
