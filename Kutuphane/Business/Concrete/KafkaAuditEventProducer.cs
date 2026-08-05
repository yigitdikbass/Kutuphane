using Business.Abstract;
using Confluent.Kafka;
using Core.DTOs;
using Microsoft.Extensions.Configuration;
using System.Text.Json;

namespace Business.Concrete;

// Singleton olarak kayıtlı: Confluent.Kafka'nın IProducer'ı thread-safe'tir
// ve tek bir örnek üzerinden tüm uygulama boyunca paylaşılması önerilir.
// Program.cs → builder.Services.AddSingleton<IAuditEventProducer, KafkaAuditEventProducer>();
public class KafkaAuditEventProducer : IAuditEventProducer, IDisposable
{
    private readonly IProducer<Null, string> _producer;
    private readonly string _topic;

    public KafkaAuditEventProducer(IConfiguration configuration)
    {
        var kafkaSection = configuration.GetSection("KafkaSettings");
        var bootstrapServers = kafkaSection["BootstrapServers"] ?? "localhost:29092";
        _topic = kafkaSection["AuditEventsTopic"] ?? "library-audit-events";

        var config = new ProducerConfig { BootstrapServers = bootstrapServers };
        _producer = new ProducerBuilder<Null, string>(config).Build();
    }

    public async Task PublishAsync(string action, string details, string userEmail = "System", string ipAddress = "N/A")
    {
        var auditEvent = new AuditEvent
        {
            Action = action,
            Details = details,
            UserEmail = string.IsNullOrEmpty(userEmail) ? "System" : userEmail,
            IpAddress = string.IsNullOrEmpty(ipAddress) ? "N/A" : ipAddress
        };

        string payload = JsonSerializer.Serialize(auditEvent);

        // Kafka'ya yazma başarısız olsa bile ana işlemi (login, kitap ekleme vb.)
        // engellememesi için hatayı yutup logluyoruz; audit log kritik yol değildir.
        try
        {
            await _producer.ProduceAsync(_topic, new Message<Null, string> { Value = payload });
        }
        catch (ProduceException<Null, string> ex)
        {
            Console.WriteLine($"[AuditEvent] Kafka'ya yazılamadı: {ex.Error.Reason}");
        }
    }

    public void Dispose()
    {
        _producer.Flush(TimeSpan.FromSeconds(3));
        _producer.Dispose();
    }
}
