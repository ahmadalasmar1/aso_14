using class1.Models;
using Microsoft.EntityFrameworkCore;

namespace class1.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<User> users {  get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source=.;database=mvc_14;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False");
        }
    }
}
