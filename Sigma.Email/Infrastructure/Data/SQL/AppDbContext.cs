using Microsoft.EntityFrameworkCore;
using Sigma.Suppliers.Infrastructure.Data.Models;

namespace Sigma.Email.Infrastructure.Data.SQL
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
        {
        }

        public DbSet<EmailLogger> EmailLogger { get; set; }
    }
}
