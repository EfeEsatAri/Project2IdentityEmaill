using Project2IdentityEmaill.Entities;
using System.Collections.Generic;

namespace Project2IdentityEmaill.Models
{
    public class DashboardViewModel
    {
        public int TotalMessages { get; set; }       
        public int IncomingMessages { get; set; }    
        public int SentMessages { get; set; }    
        public int TotalUsers { get; set; }
        public int StarredMessages { get; set; }
        public int UnreadMessages { get; set; }
        public int TotalCategories { get; set; }
        public List<Message> Last5Messages { get; set; } 
    }
}
