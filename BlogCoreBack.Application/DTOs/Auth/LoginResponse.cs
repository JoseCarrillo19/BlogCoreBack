namespace BlogCoreBack.Application.DTOs.Auth
{
    public class LoginResponse
    {
        public bool Status { get; set; }
        public string? Message { get; set; }
        public TokenResponse? Data { get; set; }
    }
}
