using BlogCoreBack.Application.DTOs;
using BlogCoreBack.Application.Interfaces;
using BlogCoreBack.Application.Utilities;
using BlogCoreBack.Domain.IRepositories;

namespace BlogCoreBack.Application.Services
{
    public class AuthService(IUsuarioRepository repo, ITokenService tokenService) : IAuthService
    {
        private readonly IUsuarioRepository _repo = repo;
        private readonly ITokenService _tokenService = tokenService;

        public async Task<TokenResponse> LoginAsync(LoginRequest request)
        {
            var user = await _repo.ObtenerPorEmailAsync(request.Email);
            if (user is null) throw new Exception("Credenciales inválidas.");

            var rawPassword = EncriptadorAES.Decrypt(request.Password);
            var passwordOk = BCrypt.Net.BCrypt.Verify(rawPassword, user.PasswordHash);

            if (!passwordOk)
                throw new Exception("Credenciales inválidas.");

            return await _tokenService.GenerarTokensAsync(user);
        }

        public async Task<TokenResponse> RefrescarTokenAsync(string refreshToken)
        {
            return await _tokenService.RefrescarTokenAsync(refreshToken);
        }

        public async Task<bool> CheckSessionAsync(string accessToken)
        {
            return  _tokenService.ValidarAccessToken(accessToken);
        }
    }
}
