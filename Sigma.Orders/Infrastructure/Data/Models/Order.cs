using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sigma.Orders.Infrastructure.Data.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }
        public string UserId { get; set; }
        public int CartHeaderId { get; set; }

        [Range(0, double.MaxValue), Column(TypeName = "decimal(18,2)")]
        public decimal OrderTotal { get; set; }
        public string OrderStatus { get; set; } = "New";
        public DateTime Created { get; set; } = DateTime.UtcNow;
        public DateTime Updated { get; set; } = DateTime.UtcNow;
    }
}
