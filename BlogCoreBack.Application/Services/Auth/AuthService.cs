using System.Threading.Tasks;
using BlogCoreBack.Application.Abstractions.Security;
using BlogCoreBack.Application.DTOs.Auth;
using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.Repositories;
using BlogCoreBack.Application.Interfaces.Auth;

namespace BlogCoreBack.Application.Services.Auth;

public class AuthService(
    IUsuarioRepository repo,
    ITokenService tokenService,
    IPasswordDecryptor passwordDecryptor) : IAuthService
{
    private const string InvalidCredentialsMessage = "Credenciales inválidas.";

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var user = await repo.ObtenerPorEmailAsync(request.Email);
        if (user is null || !BCrypt.Net.BCrypt.Verify(passwordDecryptor.Decrypt(request.Password), user.PasswordHash))
        {
            return new LoginResponse
            {
                Status = false,
                Message = InvalidCredentialsMessage
            };
        }

        if (!user.Activo)
        {
            return new LoginResponse
            {
                Status = false,
                Message = "Tu cuenta ha sido bloqueada. Contacta al Super Administrador para más información."
            };
        }

        var tokens = await tokenService.GenerarTokensAsync(user);
        return new LoginResponse
        {
            Status = true,
            Message = "Login exitoso",
            Data = tokens
        };
    }

    public Task<TokenResponse> RefrescarTokenAsync(string refreshToken) =>
        tokenService.RefrescarTokenAsync(refreshToken);

    public Task<bool> CheckSessionAsync(string accessToken) =>
        Task.FromResult(tokenService.ValidarAccessToken(accessToken));
}
