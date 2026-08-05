namespace LibraryBackend.DTOs
{
    public class MessageDetailDto
    {
        public int Id { get; set; }
        public string SenderEmail { get; set; }
        public string ReceiverEmail { get; set; }
        public string MessageText { get; set; }
        public DateTime SendDate { get; set; }
    }
}