using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sigma.Suppliers.Infrastructure.Data.Models
{
    public class EmailLogger
    {
        public int Id { get; set; }
        public string Email { get; set; }

        [Column(TypeName = "nvarchar(max)")]
        public string Message { get; set; }

        public DateTime? DateSent { get; set; } = DateTime.UtcNow;
    }
}
