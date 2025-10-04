using Sigma.Contracts;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sigma.Orders.Application.DTOs
{
    public class APIResponse<T>
    {
        public T? Data { get; set; }
        public int TotalCount { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; } = "";
    }
    public class AddOrderDTO
    {
        public string UserId { get; set; }
        public int CartHeaderId { get; set; }

        [Range(0, double.MaxValue), Column(TypeName = "decimal(18,2)")]
        public decimal OrderTotal { get; set; }
        public string OrderStatus { get; set; } = "New";
        public DateTime Created { get; set; } = DateTime.UtcNow;
        public DateTime Updated { get; set; } = DateTime.UtcNow;
    }

    public class UpdateOrderDTO
    {
        [Key]
        public int Id { get; set; }
        public string OrderStatus { get; set; } = "";
        public DateTime Updated { get; set; } = DateTime.UtcNow;
    }

    //public class OrderDTO
    //{
    //    [Key]
    //    public int Id { get; set; }
    //    public string UserId { get; set; }
    //    public int CartHeaderId { get; set; }

    //    [Range(0, double.MaxValue), Column(TypeName = "decimal(18,2)")]
    //    public decimal OrderTotal { get; set; }
    //    public string OrderStatus { get; set; } = "";
    //    public DateTime Created { get; set; }
    //    public DateTime Updated { get; set; }
    //}

    public class OrderDetailsWithCartDTO
    {
        public OrderDTO Order { get; set; }
        public CartDetailsForUserDto CartDetailsForUserDto { get; set; }
    }
}
