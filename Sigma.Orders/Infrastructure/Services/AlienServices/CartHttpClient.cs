using Sigma.Contracts;
using Sigma.Orders.Application.DTOs;

namespace Sigma.Orders.Infrastructure.Services.AlienServices
{
    public class CartHttpClient : ICartClient
    {
        private HttpClient _httpClient;

        public CartHttpClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<CartDetailsForUserDto> GetCartDetails(int headerId)
        {
            var response =await _httpClient.GetFromJsonAsync<APIResponse<CartDetailsForUserDto>>(
                $"api/shoppingcart/GetCartDetailsByHeaderIdForOrder?headerId={headerId}");

            return response?.Data ?? new CartDetailsForUserDto();
        }
    }
}
