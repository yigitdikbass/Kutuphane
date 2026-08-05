using Core.Results;

namespace Business.Abstract;

public interface IChatBotService
{
    Task<DataResult<string>> AskAsync(string message);
}