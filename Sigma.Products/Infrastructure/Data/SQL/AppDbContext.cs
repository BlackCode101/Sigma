using Microsoft.EntityFrameworkCore;
using Sigma.Products.Infrastructure.Data.Models;

namespace Sigma.Products.Infrastructure.Data.SQL
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
    }
}
