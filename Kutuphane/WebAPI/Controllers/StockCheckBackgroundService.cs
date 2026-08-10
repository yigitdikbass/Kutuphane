using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.SignalR;
using Confluent.Kafka;
using Newtonsoft.Json.Linq;
using WebAPI.Hubs;

namespace WebAPI.Services
{
    public class StockCheckBackgroundService : BackgroundService
    {
        private readonly IHubContext<StockHub> _hubContext;
        private readonly ILogger<StockCheckBackgroundService> _logger;
        private readonly string _bootstrapServers;
        private readonly string _topic;
        private readonly string _groupId;

        public StockCheckBackgroundService(
            IHubContext<StockHub> hubContext,
            ILogger<StockCheckBackgroundService> logger,
            IConfiguration configuration)
        {
            _hubContext = hubContext;
            _logger = logger;

            var kafkaSection = configuration.GetSection("KafkaSettings");
            _bootstrapServers = kafkaSection["BootstrapServers"] ?? "localhost:29092";
            _topic = kafkaSection["Topic"] ?? throw new InvalidOperationException("KafkaSettings:Topic appsettings.json içinde tanımlı olmalı.");
            _groupId = kafkaSection["GroupId"] ?? "library-stock-signalr-group";
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Kafka tabanlı stok takip arka plan servisi çalışmaya başladı.");

            var config = new ConsumerConfig
            {
                BootstrapServers = _bootstrapServers,
                GroupId = _groupId,
                AutoOffsetReset = AutoOffsetReset.Earliest,
                EnableAutoCommit = true
            };

            using var consumer = new ConsumerBuilder<Ignore, string>(config).Build();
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

                            if (consumeResult != null && !string.IsNullOrEmpty(consumeResult.Message.Value))
                            {
                                var jsonObject = JObject.Parse(consumeResult.Message.Value);
                                
                                var afterNode = jsonObject["payload"]?["after"] as JObject;

                                if (afterNode != null)
                                {
                                    string bookTitle = afterNode["Title"]?.ToString() ?? "Bilinmeyen Kitap";
                                    int stock = afterNode["Stock"]?.Value<int>() ?? 0;

                                
                                    if (stock <= 0)
                                    {
                                        string message = $"[KAFKA UYARI] '{bookTitle}' adlı kitabın stoğu TÜKENDİ!";
                                        _logger.LogInformation(message);

                                        _hubContext.Clients.All.SendAsync("ReceiveStockAlert", message, stoppingToken);
                                    }
                                }
                            }
                        }
                        catch (ConsumeException ex)
                        {
                            _logger.LogError($"Kafka tüketim hatası: {ex.Error.Reason}");
                        }
                        catch (Exception ex)
                        {
                          
                            _logger.LogError(ex, "Stok mesajı işlenirken beklenmeyen hata (atlanıyor)");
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
}