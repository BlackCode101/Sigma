using Microsoft.EntityFrameworkCore;
using Sigma.Orders.Infrastructure.Data.Models;
using Sigma.Orders.Infrastructure.Repository.Interfaces;
using Sigma.Products.Infrastructure.Data.SQL;

namespace Sigma.Orders.Infrastructure.Repository.Implementation
{
    public class OrderRepository : IOrderRepository
    {
        private AppDbContext _appDbContext;
        public OrderRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<int> AddOrder(Order order)
        {
            _appDbContext.Orders.Add(order);
             await _appDbContext.SaveChangesAsync();
            return order.Id;
        }

        public async Task<int> UpdateOrder(Order order)
        {
            _appDbContext.Entry(order).State = EntityState.Modified;
            return await _appDbContext.SaveChangesAsync();
        }

        public async Task<int> DeleteOrder(int orderId)
        {
            var order = GetOrderById(orderId);

            if (order != null)
            {
                _appDbContext.Remove(order);
                return await _appDbContext.SaveChangesAsync();
            }
            else
            {
                return 0;
            }
        }

        public async Task<Order?> GetOrderById(int orderId)
        {
            var order = await _appDbContext.Orders.FindAsync(orderId);
            if(order != null)
            {
                return order;
            }
            else
            {
                return null;
            }
        }

        public async Task<Order?> GetOrderByHeaderId(int headerId)
        {
            return await _appDbContext.Orders.FirstOrDefaultAsync(o => o.CartHeaderId == headerId);
        }

        public async Task<Order?> GetOrderByUserId(string userId)
        {
            return await _appDbContext.Orders.FirstOrDefaultAsync(o => o.UserId == userId);
        }

    }
}
