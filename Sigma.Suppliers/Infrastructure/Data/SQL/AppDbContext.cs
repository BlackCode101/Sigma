using Microsoft.EntityFrameworkCore;
using Sigma.Suppliers.Infrastructure.Data.Models;

namespace Sigma.Suppliers.Infrastructure.Data.SQL
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
        {
        }

        public DbSet<Supplier> Suppliers { get; set; }
    }
}
