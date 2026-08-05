namespace LibraryBackend.DTOs
{
    public class MessageCreateDto
    {
        public string SenderEmail { get; set; }
        public string ReceiverEmail { get; set; }
        public string MessageText { get; set; }
    }
}