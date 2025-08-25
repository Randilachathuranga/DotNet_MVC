
using Microsoft.EntityFrameworkCore;

namespace MyAspApp.Data
{
    public class MyAppContext : DbContext
    {
        public MyAppContext(DbContextOptions<MyAppContext> options)
            : base(options)
        {
            
        }

        public DbSet<Models.Item> Items { get; set; }
    }
}
