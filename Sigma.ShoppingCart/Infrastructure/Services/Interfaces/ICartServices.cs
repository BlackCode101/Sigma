using Sigma.Contracts;
using Sigma.ShoppingCart.Application.DTOs;
using Sigma.ShoppingCart.Infrastructure.Data.Models;

namespace Sigma.ShoppingCart.Infrastructure.Services.Interfaces
{
    public interface ICartServices
    {
        Task<int> UpsertShoppingCart(UpsertCartDto upsertCartDto);
        Task<bool> DeleteShoppingCart(int headerId);
        Task<bool> DeleteUserShoppingCart(string userId);
        Task<CartHeaderDto?> GetCartHearderByUserId(string userId);
        Task<List<CartDetailsDto>?> GetCartDetailsByHeaderIdBasic(int headerId);
        Task<CartHeaderDto?> GetCartHearder(int id);
        Task<CartHeaderDto?> GetCartHearderForOrder(int id);
        Task<CartDetailsDto?> GetCartDetails(int id);
        Task<CartDetailsForUserDto?> GetCartForUser(string userId);
        Task<CartDetailsForUserDto?> GetCartDetailsByHeaderId(int headerId);
        Task<CartDetailsForUserDto> GetCartDetailsByHeaderIdForOrder(int headerId);

    }
}
