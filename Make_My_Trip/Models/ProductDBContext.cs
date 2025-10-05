using Microsoft.EntityFrameworkCore;

namespace Make_My_Trip.Models
{
    public class ProductDBContext : DbContext
    { 
        public ProductDBContext(DbContextOptions<ProductDBContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }

        public DbSet<UserModel> Users { get; set; }

    }
}
