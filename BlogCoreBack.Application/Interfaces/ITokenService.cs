using BlogCoreBack.Application.DTOs;
using BlogCoreBack.Domain.Entities;

namespace BlogCoreBack.Application.Interfaces
{
    public interface ITokenService
    {
        Task<TokenResponse> GenerarTokensAsync(Usuario usuario);
        Task<TokenResponse> RefrescarTokenAsync(string refreshToken);
        bool ValidarAccessToken(string token);
        Task<bool> CheckSessionAsync(string accessToken);
    }
}
