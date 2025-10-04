using Azure;
using Sigma.Contracts;
using Sigma.Products.Application.DTOs;

namespace Sigma.Products.Infrastructure.Services.AlienServices
{
    public class SupplierHttpClient : ISupplierClient
    {
        private readonly HttpClient _httpClient;
        public SupplierHttpClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IReadOnlyList<SupplierShortDTO>> GetSuppliersByIdsBasicAsync(IEnumerable<int> ids)
        {
            Serilog.Log.Information("GetSuppliersByIdsBasicAsync called with ids: {Ids}", string.Join(", ", ids));
            //var query = string.Join("&", ids.Select(i => $"ids={i}"));
            if (ids.Any())
            {
                var query = string.Join(",", ids);
                var response = await _httpClient.GetFromJsonAsync<APIResponse<List<SupplierShortDTO>>>(
                    $"/api/supplier/GeSuppliersByIdsBasic?ids={query}"
                );
             return response?.Data ?? new List<SupplierShortDTO>();
            }
            return  new List<SupplierShortDTO>();
        }

        public async Task<SupplierShortDTO> GetSupplierByIdBasicAsync(int id)
        {
            var response = await _httpClient.GetFromJsonAsync<APIResponse<SupplierShortDTO>>(
                $"/api/supplier/GeSupplierById/{id}"
            );

            return response?.Data ?? new SupplierShortDTO();
        }

        public async Task<IReadOnlyList<SupplierDTO>> GetSuppliersByIdsAsync(IEnumerable<int> ids)
        {
            //var query = string.Join("&", ids.Select(i => $"ids={i}"));
            var query = string.Join(",", ids);
            var response = await _httpClient.GetFromJsonAsync<APIResponse<List<SupplierDTO>>>(
                $"/api/supplier/GeSuppliersByIds?ids={query}"
            );

            return response?.Data ?? new List<SupplierDTO>();
        }
        
    }
}
