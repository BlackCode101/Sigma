using Microsoft.EntityFrameworkCore;
using Sigma.ShoppingCart.Application.DTOs;
using Sigma.ShoppingCart.Infrastructure.Data.Models;
using Sigma.ShoppingCart.Infrastructure.Data.SQL;
using Sigma.ShoppingCart.Infrastructure.Repository.Interfaces;

namespace Sigma.ShoppingCart.Infrastructure.Repository.Implementation
{
    public class CartRepository : ICartRepository
    {
        private AppDbContext _appDbContext;

        public CartRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<int> UpsertShoppingCartHeader(CartHearder cartHeader)
        {
            if (cartHeader.CartHeaderId <= 0)
            {
                await _appDbContext.CartHeader.AddAsync(cartHeader);
                await _appDbContext.SaveChangesAsync();
                return cartHeader.CartHeaderId;
            }
            else
            {
                var cartHeaderDb = await _appDbContext.CartHeader.FindAsync(cartHeader.CartHeaderId);
                if (cartHeaderDb == null)
                {
                    return 0;
                }

                if (cartHeaderDb.CouponCode != cartHeader.CouponCode)
                {
                    cartHeaderDb.CouponCode = cartHeader.CouponCode;
                    await _appDbContext.SaveChangesAsync();
                }

                return cartHeaderDb.CartHeaderId;
            }
        }

        public async Task<int> UpsertShoppingCartDetails(List<CartDetails> cartDetails)
        {

            var cartHeaderId = cartDetails.First().CartHeaderId;
            var cartDetailsDb = await _appDbContext.CartDetails.Where(c => c.CartHeaderId == cartHeaderId).ToListAsync();

            foreach (var item in cartDetails)
            {
                var existing = cartDetailsDb.FirstOrDefault(c => c.ProductId == item.ProductId);

                if (existing == null)
                {
                    await _appDbContext.CartDetails.AddAsync(item);
                }
                else
                {
                    existing.Count = item.Count;
                }
            }
            return await _appDbContext.SaveChangesAsync();
        }

        public async Task<CartHearder?> GetCartHearder(int id)
        {
            return await _appDbContext.CartHeader
                .FirstOrDefaultAsync(h => h.CartHeaderId == id && !h.OrderPlaced);
        }

        public async Task<CartHearder?> GetCartHearderForOrder(int id)
        {
            return await _appDbContext.CartHeader.FindAsync(id);
        }

        public async Task<CartHearder?> GetCartHearderByUserId(string userId)
        {
            return await _appDbContext.CartHeader.FirstOrDefaultAsync(u => u.UserId == userId && !u.OrderPlaced);
        }

        public async Task<CartDetails?> GetCartDetails(int id)
        {
            return await _appDbContext.CartDetails.FindAsync(id);
        }

        public async Task<List<CartDetails>?> GetCartDetailsByHeaderId(int headerId)
        {
            return await _appDbContext.CartDetails.Where(c => c.CartHeaderId == headerId).ToListAsync();
        }

        public async Task<bool> DeleteShoppingCart(int headerId)
        {
            var cartHeaderDb = await _appDbContext.CartHeader.FindAsync(headerId);
            if (cartHeaderDb != null)
            {
                var cartDetailsDb = await _appDbContext.CartDetails.Where(c => c.CartHeaderId == headerId).ToListAsync();
                _appDbContext.CartHeader.Remove(cartHeaderDb);
                _appDbContext.CartDetails.RemoveRange(cartDetailsDb);
                await _appDbContext.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<bool> DeleteUserShoppingCart(string userId)
        {
            var cartHeaderDb = await _appDbContext.CartHeader.FirstOrDefaultAsync(h => h.UserId == userId);
            if (cartHeaderDb != null)
            {
                var cartDetailsDb = await _appDbContext.CartDetails.Where(c => c.CartHeaderId == cartHeaderDb.CartHeaderId).ToListAsync();
                _appDbContext.CartHeader.Remove(cartHeaderDb);
                _appDbContext.CartDetails.RemoveRange(cartDetailsDb);
                await _appDbContext.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}
