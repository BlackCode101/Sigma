using Sigma.ShoppingCart.Application.DTOs;
using Sigma.ShoppingCart.Infrastructure.Data.Models;

namespace Sigma.ShoppingCart.Infrastructure.Repository.Interfaces
{
    public interface ICartRepository
    {
        Task<int> UpsertShoppingCartHeader(CartHearder cartHeader);
        Task<int> UpsertShoppingCartDetails(List<CartDetails> cartDetails);
        Task<bool> DeleteShoppingCart(int headerId);  
        Task<bool> DeleteUserShoppingCart(string userId);  
        Task<CartHearder?> GetCartHearderByUserId(string userId);
        Task<List<CartDetails>?> GetCartDetailsByHeaderId(int headerId);
        Task<CartHearder?> GetCartHearder(int id);
        Task<CartHearder?> GetCartHearderForOrder(int id);
        Task<CartDetails?> GetCartDetails(int id);
    }
}
