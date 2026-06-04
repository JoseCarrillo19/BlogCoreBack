using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using BlogCoreBack.Application.DTOs.Auth;

using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

using BlogCoreBack.Application.Interfaces.Auth;
namespace BlogCoreBack.Application.Services.Auth;

public class TokenService : ITokenService
{
	private readonly IConfiguration _config;

	private readonly IAuthRepository _usuarioRepo;

	private static readonly TimeZoneInfo ColombiaZone = TimeZoneInfo.FindSystemTimeZoneById("SA Pacific Standard Time");

	public TokenService(IConfiguration config, IAuthRepository usuarioRepo)
	{
		_config = config;
		_usuarioRepo = usuarioRepo;
	}

	public async Task<TokenResponse> GenerarTokensAsync(Usuario usuario)
	{
		SymmetricSecurityKey key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
		SigningCredentials creds = new SigningCredentials(key, "HS256");
		string rol = NormalizeRole(usuario.Rol?.Nombre);
		Claim[] claims = new Claim[3]
		{
			new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier", usuario.Id.ToString()),
			new Claim("http://schemas.microsoft.com/ws/2008/06/identity/claims/role", rol),
			new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress", usuario.Email)
		};
		DateTime expiraAccessToken = DateTime.UtcNow.AddMinutes(50.0);
		DateTime expiraRefreshToken = DateTime.UtcNow.AddMinutes(60.0);
		string? issuer = _config["Jwt:Issuer"];
		string? audience = _config["Jwt:Audience"];
		DateTime? expires = expiraAccessToken;
		JwtSecurityToken token = new JwtSecurityToken(issuer, audience, claims, null, expires, creds);
		string accessToken = new JwtSecurityTokenHandler().WriteToken(token);
		string refreshToken = Guid.NewGuid().ToString();
		await _usuarioRepo.SaveRefreshTokenAsync(usuario.Id, refreshToken, expiraRefreshToken);
		return new TokenResponse
		{
			Id = usuario.Id,
			AccessToken = accessToken,
			RefreshToken = refreshToken,
			FirstName = usuario.FirstName,
			LastName = usuario.LastName,
			Email = usuario.Email,
			PhoneNumber = usuario.PhoneNumber,
			Rol = NormalizeRole(usuario.Rol?.Nombre)
		};
	}

	public async Task<TokenResponse> RefrescarTokenAsync(string refreshToken)
	{
		DateTime colombiaNow = TimeZoneInfo.ConvertTimeFromUtc(destinationTimeZone: TimeZoneInfo.FindSystemTimeZoneById("America/Bogota"), dateTime: DateTime.UtcNow);
		RefreshToken tokenValido = await _usuarioRepo.GetRefreshTokenAsync(refreshToken);
		if (tokenValido == null || tokenValido.Expiration < colombiaNow)
		{
			throw new Exception("Refresh token inválido o expirado");
		}
		return await GenerarTokensAsync(await _usuarioRepo.GetByIdAsync(tokenValido.UsuarioId));
	}

	public bool ValidarAccessToken(string token)
	{
		try
		{
			JwtSecurityTokenHandler jwtSecurityTokenHandler = new JwtSecurityTokenHandler();
			byte[] bytes = Encoding.UTF8.GetBytes(_config["Jwt:Key"]);
			jwtSecurityTokenHandler.ValidateToken(token, new TokenValidationParameters
			{
				ValidateIssuerSigningKey = true,
				IssuerSigningKey = new SymmetricSecurityKey(bytes),
				ValidateIssuer = true,
				ValidateAudience = true,
				ValidIssuer = _config["Jwt:Issuer"],
				ValidAudience = _config["Jwt:Audience"],
				ClockSkew = TimeSpan.Zero
			}, out var _);
			return true;
		}
		catch
		{
			return false;
		}
	}

	public async Task<bool> CheckSessionAsync(int userId)
	{
		IEnumerable<RefreshToken> refreshTokens = await _usuarioRepo.ObtenerTokensActivosPorUsuarioAsync(userId);
		if (!refreshTokens.Any())
		{
			return false;
		}
		if (refreshTokens.Count() > 1)
		{
			RefreshToken ultimoToken = refreshTokens.OrderByDescending((RefreshToken t) => t.CreatedAt).First();
			await _usuarioRepo.InvalidarTokensExceptoAsync(userId, ultimoToken.Token);
		}
		return true;
	}

	public async Task LogoutAsync(string refreshToken)
	{
		await _usuarioRepo.InvalidateRefreshTokenAsync(refreshToken);
	}

	private static string NormalizeRole(string? nombre)
	{
		return string.IsNullOrWhiteSpace(nombre) ? "usuario" : nombre.Trim().ToLowerInvariant();
	}
}
