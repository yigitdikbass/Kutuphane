using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities;

[Table("Messages")] 
public class Message
{
    public int Id { get; set; }
    public string SenderEmail { get; set; } = string.Empty;
    public string ReceiverEmail { get; set; } = string.Empty;
    public string MessageText { get; set; } = string.Empty;
    public DateTime SendDate { get; set; }
}