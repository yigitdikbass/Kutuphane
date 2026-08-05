using Business.Abstract;
using Confluent.Kafka;
using Core.DTOs;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace Business.Concrete;

// Projedeki TÜM audit olaylarının (login, kitap ekleme, ödünç alma, CDC
// tabanlı değişiklikler, vs.) DB'ye yazıldığı tek nokta. IAuditEventProducer
// üzerinden kim yayınlarsa yayınlasın, buraya düşer.
public class AuditEventConsumerService : BackgroundService
{
    private readonly string _bootstrapServers;
    private readonly string _topic;
    private readonly string _groupId;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<AuditEventConsumerService> _logger;

    public AuditEventConsumerService(
        IServiceScopeFactory scopeFactory,
        IConfiguration configuration,
        ILogger<AuditEventConsumerService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;

        var kafkaSection = configuration.GetSection("KafkaSettings");
        _bootstrapServers = kafkaSection["BootstrapServers"] ?? "localhost:29092";
        _topic = kafkaSection["AuditEventsTopic"] ?? "library-audit-events";
        _groupId = kafkaSection["AuditEventsGroupId"] ?? "library-audit-writer-group";
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var config = new ConsumerConfig
        {
            BootstrapServers = _bootstrapServers,
            GroupId = _groupId,
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = true
        };

        using var consumer = new ConsumerBuilder<Null, string>(config).Build();
        consumer.Subscribe(_topic);

        await Task.Run(() =>
        {
            try
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    try
                    {
                        var consumeResult = consumer.Consume(stoppingToken);
                        if (consumeResult?.Message?.Value == null) continue;

                        var auditEvent = JsonSerializer.Deserialize<AuditEvent>(consumeResult.Message.Value);
                        if (auditEvent == null) continue;

                        using var scope = _scopeFactory.CreateScope();
                        var auditLogService = scope.ServiceProvider.GetRequiredService<IAuditLogService>();

                        auditLogService
                            .LogAsync(auditEvent.Action, auditEvent.Details, auditEvent.UserEmail, auditEvent.IpAddress)
                            .GetAwaiter().GetResult();
                    }
                    catch (ConsumeException ex)
                    {
                        _logger.LogError("Audit event tüketim hatası: {Reason}", ex.Error.Reason);
                    }
                    catch (JsonException ex)
                    {
                        _logger.LogError("Audit event JSON parse hatası: {Message}", ex.Message);
                    }
                    catch (Exception ex)
                    {
                        // KRİTİK: Yakalanmayan bir hata bu BackgroundService'i çökertip
                        // .NET'in varsayılan davranışıyla (StopHost) tüm API'yi kapatabilir.
                        // Tek bir olayın DB'ye yazılamaması yüzünden API çökmemeli.
                        _logger.LogError(ex, "Audit event işlenirken beklenmeyen hata (atlanıyor)");
                    }
                }
            }
            catch (OperationCanceledException)
            {
                consumer.Close();
            }
        }, stoppingToken);
    }
}