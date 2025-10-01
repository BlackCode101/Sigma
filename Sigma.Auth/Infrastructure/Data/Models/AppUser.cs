using Microsoft.AspNetCore.Identity;

namespace Sigma.Auth.Infrastructure.Data.Models
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; } = "";
        public DateTime DateOfBirth { get; set; }
        public string KnownAs { get; set; } = "";
        public DateTime Created { get; set; } = DateTime.UtcNow;
        public DateTime LastActive { get; set; } = DateTime.UtcNow;
    }
}
