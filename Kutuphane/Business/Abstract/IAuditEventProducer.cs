using Core.DTOs;

namespace Business.Abstract;

// Uygulamanın her yerinden çağrılacak tek nokta: bir olayı Kafka'ya yazar.
// Kim çağırırsa çağırsın (controller, background service, CDC consumer),
// DB'ye yazan tek yer AuditEventConsumerService olur.
public interface IAuditEventProducer
{
    Task PublishAsync(string action, string details, string userEmail = "System", string ipAddress = "N/A");
}
