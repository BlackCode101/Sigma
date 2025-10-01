using Sigma.Contracts;
using Sigma.Orders.Application.DTOs;
using Sigma.Orders.Infrastructure.Data.Models;
using Sigma.Orders.Infrastructure.Repository.Implementation;

namespace Sigma.Orders.Infrastructure.Repository.Interfaces
{
    public interface IOrderRepository
    {
        Task<int> AddOrder(Order order);
        Task<int> UpdateOrder(Order order);
        Task<int> DeleteOrder(int orderId);
        Task<Order?> GetOrderById(int orderId);
        Task<Order?> GetOrderByHeaderId(int headerId);
        Task<Order?> GetOrderByUserId(string userId);
         
    }
}
