using Microsoft.EntityFrameworkCore;
using Sigma.ShoppingCart.Infrastructure.Data.Models;

namespace Sigma.ShoppingCart.Infrastructure.Data.SQL
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
        {
        }

        public DbSet<CartHearder> CartHeader { get; set; }
        public DbSet<CartDetails> CartDetails { get; set; }
    }
}
