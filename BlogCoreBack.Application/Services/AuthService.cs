using BlogCoreBack.Application.DTOs.Auth;
using BlogCoreBack.Application.Interfaces;
using BlogCoreBack.Application.Utilities;
using BlogCoreBack.Domain.IRepositories;

namespace BlogCoreBack.Application.Services
{
    public class AuthService(IUsuarioRepository repo, ITokenService tokenService) : IAuthService
    {
        private readonly IUsuarioRepository _repo = repo;
        private readonly ITokenService _tokenService = tokenService;

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            var user = await _repo.ObtenerPorEmailAsync(request.Email);

            if (!user!.Activo)
            {
                return new LoginResponse
                {
                    Status = false,
                    Message = "Tu cuenta ha sido bloqueada. Contacta al Super Administrador para más información."
                };
            }

            if (user is null)
            {
                return new LoginResponse
                {
                    Status = false,
                    Message = "Credenciales inválidas (usuario no encontrado)"
                };
            }

            var rawPassword = EncriptadorAES.Decrypt(request.Password);
            var passwordOk = BCrypt.Net.BCrypt.Verify(rawPassword, user.PasswordHash);

            if (!passwordOk)
            {
                return new LoginResponse
                {
                    Status = false,
                    Message = "Credenciales inválidas (contraseña incorrecta)"
                };
            }

            var tokens = await _tokenService.GenerarTokensAsync(user);
            return new LoginResponse
            {
                Status = true,
                Message = "Login exitoso",
                Data = tokens
            };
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
