using restapi_test.Models;
using System.Text;
using System.Text.Json;

namespace restapi_test.Services
{
    public class CatalogService
    {
        private readonly HttpClient _http;
        private readonly string _baseUrl;

        public CatalogService(HttpClient http, IConfiguration config)
        {
            _http = http;
            _baseUrl = config["CatalogServiceUrl"]!;
        }

        // Récupérer un produit depuis le Service Catalogue
        public async Task<ProductDto?> GetProductById(int id)
        {
            var response = await _http.GetAsync($"{_baseUrl}/api/products/{id}");

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<ProductDto>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        // Mettre à jour le stock dans le Service Catalogue
        public async Task UpdateStock(int id, int newStock)
        {
            var body = JsonSerializer.Serialize(new { stock = newStock });
            var content = new StringContent(body, Encoding.UTF8, "application/json");
            await _http.PutAsync($"{_baseUrl}/api/products/{id}/stock", content);
        }
    }
}
