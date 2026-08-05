using Core.DTOs;
using Core.Entities;
using Core.Results;
using LibraryBackend.DTOs;

namespace Business.Abstract;

public interface IMessageService
{
    DataResult<List<Message>> GetMessageHistory(string user1, string user2);
    Task<Result> SendMessageAsync(MessageCreateDto messageDto);
}