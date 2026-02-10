using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Project2IdentityEmaill.Entities;

namespace Project2IdentityEmaill.Context
{
    public class EmailContext : IdentityDbContext<AppUser>
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-0SC4E7S\\SQLEXPRESS;initial Catalog=Project2EmailDb;integrated Security=true;trust server certificate=true");
        }
        public DbSet<Message> Messages { get; set; }
        public DbSet<MessageCategory> MessageCategories { get; set; }
    }
}
