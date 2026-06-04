using System.Threading.Tasks;
using BCrypt.Net;
using BlogCoreBack.Application.DTOs.Auth;

using BlogCoreBack.Application.Common.Security;
using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.Repositories;

using BlogCoreBack.Application.Interfaces.Auth;
namespace BlogCoreBack.Application.Services.Auth;

public class AuthService(IUsuarioRepository repo, ITokenService tokenService) : IAuthService
{
	private readonly IUsuarioRepository _repo = repo;

	private readonly ITokenService _tokenService = tokenService;

	public async Task<LoginResponse> LoginAsync(LoginRequest request)
	{
		Usuario user = await repo.ObtenerPorEmailAsync(request.Email);
		if (user == null)
		{
			return new LoginResponse
			{
				Status = false,
				Message = "Credenciales inválidas (usuario no encontrado)"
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
		string rawPassword = EncriptadorAES.Decrypt(request.Password);
		if (!BCrypt.Net.BCrypt.Verify(rawPassword, user.PasswordHash))
		{
			return new LoginResponse
			{
				Status = false,
				Message = "Credenciales inválidas (contraseña incorrecta)"
			};
		}
		TokenResponse tokens = await tokenService.GenerarTokensAsync(user);
		return new LoginResponse
		{
			Status = true,
			Message = "Login exitoso",
			Data = tokens
		};
	}

	public async Task<TokenResponse> RefrescarTokenAsync(string refreshToken)
	{
		return await tokenService.RefrescarTokenAsync(refreshToken);
	}

	public async Task<bool> CheckSessionAsync(string accessToken)
	{
		return tokenService.ValidarAccessToken(accessToken);
	}
}
