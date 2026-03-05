using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Net_2026_Simon_Estrada.Models;

namespace Net_2026_Simon_Estrada.Services
{
    public interface IApiService
    {
        Task<SignInResponse?> SignInAsync(SignInRequest request);
        Task<CompanyResponse?> GetCompanyAsync(string token, string companyId);
    }

    public class ApiService : IApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public ApiService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _httpClient.BaseAddress = new Uri(_configuration["ApiSettings:BaseUrl"] ?? "https://fleetsapapiqa2.azurewebsites.net/");
        }

        public async Task<SignInResponse?> SignInAsync(SignInRequest request)
        {
            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("Api/SignIn", content);
            response.EnsureSuccessStatusCode();

            var responseBody = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<SignInResponse>(responseBody, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        public async Task<CompanyResponse?> GetCompanyAsync(string token, string companyId)
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var response = await _httpClient.GetAsync($"Api/Company?CompanyId={companyId}");
            response.EnsureSuccessStatusCode();

            var responseBody = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<CompanyResponse>(responseBody, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
    }
}
