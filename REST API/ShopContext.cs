using Microsoft.EntityFrameworkCore;

namespace REST_API
{
    public class ShopContext(DbContextOptions<ShopContext> options) : DbContext(options)
    {
        public DbSet<Product> Products { get; set; }
    }
}
