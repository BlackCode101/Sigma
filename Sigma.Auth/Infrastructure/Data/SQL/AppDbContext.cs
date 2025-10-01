using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Sigma.Auth.Infrastructure.Data.Models;

namespace Sigma.Auth.Infrastructure.Data.SQL
{
    public class AppDbContext:IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
        {
        }

        public DbSet<AppUser> AppUsers { get; set; }
    }
}
