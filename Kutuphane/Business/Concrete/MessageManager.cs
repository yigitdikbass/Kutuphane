using Business.Abstract;
using Core.DTOs;
using Core.Entities;
using Core.Results;
using DataAccess.Abstract;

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
        var messages = _messageRepository.GetAll(m =>
            (m.SenderEmail == user1 && m.ReceiverEmail == user2) ||
            (m.SenderEmail == user2 && m.ReceiverEmail == user1))
            .OrderBy(m => m.SendDate)
            .ToList();

        return new DataResult<List<Message>>(messages, true, "Mesaj geçmişi getirildi.");
    }

    public Task<Result> SendMessageAsync(MessageCreateDto messageDto)
    {
        if (string.IsNullOrEmpty(messageDto.MessageText))
        {
            return Task.FromResult(new Result(false, "Mesaj içeriği boş olamaz."));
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
            return Task.FromResult(new Result(true, "Mesaj başarıyla kaydedildi."));
        }
        catch (Exception)
        {
            
            return Task.FromResult(new Result(false, "Mesaj kaydedilirken bir hata oluştu."));
        }
    }
}