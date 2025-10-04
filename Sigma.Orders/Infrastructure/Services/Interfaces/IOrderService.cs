using Sigma.Contracts;
using Sigma.Orders.Application.DTOs;
using Sigma.Orders.Infrastructure.Data.Models;

namespace Sigma.Orders.Infrastructure.Services.Interfaces
{
    public interface IOrderService
    {
        Task<int> AddOrder(AddOrderDTO orderdto);
        Task<int> UpdateOrder(UpdateOrderDTO orderDto);
        Task<int> DeleteOrder(int orderId);
        Task<OrderDTO?> GetOrderById(int orderId);
        Task<OrderDTO?> GetOrderByHeaderId(int headerId);
        Task<OrderDTO?> GetOrderByUserId(string userId);
        Task<OrderDetailsWithCartDTO?> GetOrderDetailById(int orderId);
        Task<OrderDetailsWithCartDTO?> GetOrderDetailsByHeaderId(int headerId);
        Task<OrderDetailsWithCartDTO?> GetOrderDetailsByUserId(string userId);

       
    }
}
