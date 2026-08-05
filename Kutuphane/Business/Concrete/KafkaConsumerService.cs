using Confluent.Kafka;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using System;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Business.Abstract;

namespace Business.Concrete;

public class KafkaConsumerService : BackgroundService
{
    private readonly string _bootstrapServers;
    private readonly string _groupId;
    private readonly string[] _topics;
    private readonly IAuditEventProducer _auditEventProducer;

    public KafkaConsumerService(IAuditEventProducer auditEventProducer, IConfiguration configuration)
    {
        _auditEventProducer = auditEventProducer;

        var kafkaSection = configuration.GetSection("KafkaSettings");
        _bootstrapServers = kafkaSection["BootstrapServers"] ?? "localhost:29092";
        _groupId = kafkaSection["AuditConsumerGroupId"] ?? "library-multitable-consumer-group";
        _topics = kafkaSection.GetSection("AuditTopics").Get<string[]>()
            ?? throw new InvalidOperationException("KafkaSettings:AuditTopics appsettings.json içinde tanımlı olmalı.");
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

        using var consumer = new ConsumerBuilder<Ignore, string>(config).Build();
        consumer.Subscribe(_topics); // Birden fazla topiğe aynı anda abone oluyoruz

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
                            string topic = consumeResult.Topic;
                            var jsonObject = JObject.Parse(consumeResult.Message.Value);

                            string op = jsonObject["payload"]?["op"]?.ToString() ?? "";
                            var afterNode = jsonObject["payload"]?["after"] as JObject;
                            var beforeNode = jsonObject["payload"]?["before"] as JObject; // <-- Önceki veriyi de yakalıyoruz

                            // Satır silindiğinde (op == "d") 'after' JSON'da null olarak gelir; bu durumda
                            // Newtonsoft bunu JValue(null) olarak parse eder, JObject değil — bu yüzden
                            // "as JObject" ile güvenli şekilde null'a düşürüyoruz, aksi halde indexlerken patlar.
                            if (afterNode != null || beforeNode != null)
                            {
                                ProcessTableEvent(topic, op, afterNode, beforeNode);
                            }
                        }
                    }
                    catch (ConsumeException ex)
                    {
                        Console.WriteLine($"Kafka tüketim hatası: {ex.Error.Reason}");
                    }
                    catch (Exception ex)
                    {
                        // KRİTİK: Bu catch olmazsa, tek bir bozuk/beklenmeyen mesaj bu
                        // BackgroundService'i çökertir ve .NET'in varsayılan davranışı
                        // (BackgroundServiceExceptionBehavior.StopHost) TÜM API'yi kapatır.
                        // O yüzden burada asla exception'ı dışarı sızdırmıyoruz;
                        // sadece o mesajı atlayıp döngüye devam ediyoruz.
                        Console.WriteLine($"Audit event mesajı işlenirken beklenmeyen hata (atlanıyor): {ex.Message}");
                    }
                }
            }
            catch (OperationCanceledException)
            {
                consumer.Close();
            }
        }, stoppingToken);
    }

    private void ProcessTableEvent(string topic, string op, JObject afterNode, JObject beforeNode)
    {
        string actionType = "";
        string details = "";

        // Hangi tablodan (topic'ten) veri geldiğini ayırt ediyoruz
        if (topic.EndsWith("Books"))
        {
            string title = (afterNode?["Title"] ?? beforeNode?["Title"])?.ToString() ?? "Bilinmeyen Kitap";
            int currentStock = afterNode?["Stock"]?.Value<int>() ?? 0;
            string currentDescription = afterNode?["Description"]?.ToString() ?? "";

            int previousStock = beforeNode?["Stock"]?.Value<int>() ?? currentStock;
            string previousDescription = beforeNode?["Description"]?.ToString() ?? "";

            int stockDiff = currentStock - previousStock;

            if (op == "c")
            {
                actionType = "Kitap Eklendi";
                details = $"Yeni kitap sisteme eklendi: '{title}', Başlangıç Stoğu: {currentStock}";
            }
            else if (op == "u")
            {
                actionType = "Kitap Güncellendi";

                var changes = new List<string>();

                if (stockDiff != 0)
                {
                    string direction = stockDiff > 0 ? $"+{stockDiff} artış" : $"{stockDiff} azalış";
                    changes.Add($"Stok: {previousStock} -> {currentStock} ({direction})");
                }

                if (currentDescription != previousDescription)
                {
                    changes.Add("Açıklama güncellendi");
                }

                string changeSummary = changes.Any() ? string.Join(", ", changes) : "Genel bilgiler güncellendi";
                details = $"Kitap: '{title}' | {changeSummary}";
            }
            else
            {
                actionType = "Kitap Silindi";
                details = $"Kitap silindi: '{title}'";
            }

            if (currentStock <= 0)
            {
                Console.WriteLine($"[KRİTİK UYARI] '{title}' adlı kitabın stoğu TÜKENDİ!");
            }
        }
        else if (topic.EndsWith("Purchases"))
        {
            int bookId = afterNode?["BookId"]?.Value<int>() ?? 0;
            int quantity = afterNode?["Quantity"]?.Value<int>() ?? 0;
            decimal unitPrice = afterNode?["UnitPrice"]?.Value<decimal>() ?? 0;
            string supplier = afterNode?["Supplier"]?.ToString() ?? "Bilinmeyen Tedarikçi";

            actionType = "Stok Alımı Yapıldı (Purchase)";
            details = $"Kitap ID: {bookId} için {quantity} adet satın alım gerçekleştirildi. Tedarikçi: {supplier}, Birim Fiyat: {unitPrice} TL";
        }
        else if (topic.EndsWith("Loans"))
        {
            int bookId = afterNode?["BookId"]?.Value<int>() ?? 0;
            int studentId = afterNode?["StudentId"]?.Value<int>() ?? 0;
            var returnDate = afterNode?["ReturnDate"]?.ToString();

            if (op == "c")
            {
                actionType = "Kitap Ödünç Verildi";
                details = $"Öğrenci ID: {studentId}, Kitap ID: {bookId} numaralı kitabı kiraladı. (Stok 1 azaldı)";
            }
            else if (op == "u" && !string.IsNullOrEmpty(returnDate) && returnDate != "null")
            {
                actionType = "Kitap İade Alındı";
                details = $"Öğrenci ID: {studentId}, Kitap ID: {bookId} numaralı kitabı iade etti. (Stok 1 arttı)";
            }
            else
            {
                actionType = "Ödünç Kaydı Güncellendi";
                details = $"Ödünç İşlemi Güncellendi - Kitap ID: {bookId}, Öğrenci ID: {studentId}";
            }
        }
        else if (topic.EndsWith("Students"))
        {
            string studentName = afterNode?["Name"]?.ToString() ?? "Öğrenci";
            string email = afterNode?["Email"]?.ToString() ?? "";

            actionType = op == "c" ? "Yeni Öğrenci Kaydı" : "Öğrenci Bilgisi Güncellendi";
            details = $"Öğrenci: {studentName} ({email})";
        }

        // Artık DB'ye direkt yazmıyoruz; aynı audit-events topic'ine publish ediyoruz.
        // DB yazma işini AuditEventConsumerService (tek merkezi consumer) yapacak.
        if (!string.IsNullOrEmpty(actionType))
        {
            _auditEventProducer.PublishAsync(actionType, details, "System (Kafka CDC)").GetAwaiter().GetResult();
        }
    }
}