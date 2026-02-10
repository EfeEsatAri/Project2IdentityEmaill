namespace Project2IdentityEmaill.Entities
{
    public class MessageCategory
    {
        public int MessageCategoryId { get; set; }
        public string CategoryName { get; set; }

        public ICollection<Message> Messages { get; set; }
    }
}
