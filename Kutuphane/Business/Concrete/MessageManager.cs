using Business.Abstract;
using Core.DTOs;
using Core.Entities;
using Core.Results;
using DataAccess.Abstract;
using LibraryBackend.DTOs;

namespace Business.Concrete;

public class MessageManager : IMessageService
{
    private readonly IMessageRepository _messageRepository;

    public MessageManager(IMessageRepository messageRepository)
    {
        _messageRepository = messageRepository;
    }

    public DataResult<List<Message>> GetMessageHistory(string user1, string user2)
    {
        // İki kullanıcı arasındaki mesajları (gönderen/alan fark etmeksizin) tarihe göre sıralayarak getirir
        var messages = _messageRepository.GetAll(m =>
            (m.SenderEmail == user1 && m.ReceiverEmail == user2) ||
            (m.SenderEmail == user2 && m.ReceiverEmail == user1))
            .OrderBy(m => m.SendDate)
            .ToList();

        return new DataResult<List<Message>>(messages, true, "Mesaj geçmişi getirildi.");
    }

    public async Task<Result> SendMessageAsync(MessageCreateDto messageDto)
    {
        if (string.IsNullOrEmpty(messageDto.MessageText))
        {
            return new Result(false, "Mesaj içeriği boş olamaz.");
        }

        var message = new Message
        {
            SenderEmail = messageDto.SenderEmail,
            ReceiverEmail = messageDto.ReceiverEmail,
            MessageText = messageDto.MessageText,
            SendDate = DateTime.Now
        };

        try
        {
            _messageRepository.Add(message);
            return new Result(true, "Mesaj başarıyla kaydedildi.");
        }
        catch (Exception ex)
        {
            return new Result(false, $"Veritabanı kayıt hatası: {ex.Message}");
        }
    }
}