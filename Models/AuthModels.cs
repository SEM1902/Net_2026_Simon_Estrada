namespace Net_2026_Simon_Estrada.Models
{
    public class SignInRequest
    {
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string AppTypeDescription { get; set; } = string.Empty;
        public string? ReCaptchaToken { get; set; }
    }

    public class SignInResponse
    {
        public string ErrorCode { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public bool Success { get; set; }
        public SignInResponseData Data { get; set; } = new();
    }

    public class SignInResponseData
    {
        public string Token { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
    }
}
