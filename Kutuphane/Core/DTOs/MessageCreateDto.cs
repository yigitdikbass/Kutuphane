namespace Core.DTOs;

public class MessageCreateDto
{
    public string SenderEmail { get; set; } = string.Empty;
    public string ReceiverEmail { get; set; } = string.Empty;
    public string MessageText { get; set; } = string.Empty;
}