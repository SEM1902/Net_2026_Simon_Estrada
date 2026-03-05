using System.Text.Json;

namespace Net_2026_Simon_Estrada.Models
{
    public class CompanyResponse
    {
        public string ErrorCode { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public bool Success { get; set; }
        public JsonElement Data { get; set; }
    }
}
