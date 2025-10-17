using Microsoft.EntityFrameworkCore;
using backend.Models;  // if you use models inside DbContext

namespace backend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; } 
        public DbSet<Book> Books { get; set; }
       
    }
}
