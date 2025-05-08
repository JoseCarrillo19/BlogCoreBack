using BlogCoreBack.Application.DTOs;

namespace BlogCoreBack.Application.Interfaces
{
    public interface IAuthService
    {
        Task<TokenResponse> LoginAsync(LoginRequest request);
        Task<TokenResponse> RefrescarTokenAsync(string refreshToken);
        Task<bool> CheckSessionAsync(string accessToken);
    }
}
