using Sigma.Contracts;
using Sigma.ShoppingCart.Application.DTOs;

namespace Sigma.ShoppingCart.Infrastructure.Services.AlienServices
{
    public class ProductClient:IProductClient
    {
        private readonly HttpClient _httpClient;
        public ProductClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<ProductShortDetaisDTO>> GetProductDetails(List<int> ids)
        {
            var query = string.Join(",", ids);
            var response = await _httpClient.GetFromJsonAsync<APIResponse<List<ProductShortDetaisDTO>>>(
                $"api/product/GetProductsByIds?ids={query}");

            return response?.Data ?? new List<ProductShortDetaisDTO>();
        }
    }
}
