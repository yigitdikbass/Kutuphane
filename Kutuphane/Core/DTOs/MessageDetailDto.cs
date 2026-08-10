namespace Core.DTOs;

public class MessageDetailDto
{
    public int Id { get; set; }
    public string SenderEmail { get; set; } = string.Empty;
    public string ReceiverEmail { get; set; } = string.Empty;
    public string MessageText { get; set; } = string.Empty;
    public DateTime SendDate { get; set; }
}