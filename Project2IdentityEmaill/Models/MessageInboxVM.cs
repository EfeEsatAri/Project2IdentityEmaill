namespace Project2IdentityEmaill.Models
{
    public class MessageInboxVM
    {
        public int MessageId { get; set; }
        public string SenderEmail { get; set; }
        public string Subject { get; set; }
        public DateTime SendDate { get; set; }
        public bool IsStatus { get; set; }
        public int? MessageCategoryId { get; set; }
        public string CategoryName { get; set; }
        public string? SenderImageUrl { get; set; }
    }
}
