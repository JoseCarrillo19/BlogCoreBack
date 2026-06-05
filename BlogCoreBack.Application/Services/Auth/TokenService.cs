using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BlogCoreBack.Application.Common.Exceptions;
using BlogCoreBack.Application.Configuration;
using BlogCoreBack.Application.DTOs.Auth;
using BlogCoreBack.Application.Interfaces.Auth;
using BlogCoreBack.Application.Services.Users;
using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.Repositories;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace BlogCoreBack.Application.Services.Auth;

public class TokenService(
    IOptions<JwtSettings> jwtOptions,
    IAuthRepository usuarioRepo) : ITokenService
{
    private readonly JwtSettings _jwt = jwtOptions.Value;

    public async Task<TokenResponse> GenerarTokensAsync(Usuario usuario)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var rol = NormalizeRole(usuario.Rol?.Nombre);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Role, rol),
            new Claim(ClaimTypes.Email, usuario.Email)
        };

        var expiraAccessToken = DateTime.UtcNow.AddMinutes(_jwt.AccessTokenMinutes);
        var expiraRefreshToken = DateTime.UtcNow.AddMinutes(_jwt.RefreshTokenMinutes);

        var token = new JwtSecurityToken(
            _jwt.Issuer,
            _jwt.Audience,
            claims,
            expires: expiraAccessToken,
            signingCredentials: creds);

        var accessToken = new JwtSecurityTokenHandler().WriteToken(token);
        var refreshToken = Guid.NewGuid().ToString();

        await usuarioRepo.SaveRefreshTokenAsync(usuario.Id, refreshToken, expiraRefreshToken);

        return new TokenResponse
        {
            Id = usuario.Id,
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            FirstName = usuario.FirstName,
            LastName = usuario.LastName,
            Email = usuario.Email,
            PhoneNumber = usuario.PhoneNumber,
            Rol = rol,
            TieneFotoPerfil = usuario.FotoPerfil is { Length: > 0 },
            FotoPerfilVersion = PerfilService.ObtenerVersionFotoPerfil(usuario)
        };
    }

    public async Task<TokenResponse> RefrescarTokenAsync(string refreshToken)
    {
        var tokenValido = await usuarioRepo.GetRefreshTokenAsync(refreshToken);
        if (tokenValido is null || tokenValido.Expiration < DateTime.UtcNow)
            throw new UnauthorizedException("Refresh token inválido o expirado.");

        var usuario = await usuarioRepo.GetByIdAsync(tokenValido.UsuarioId);
        return await GenerarTokensAsync(usuario);
    }

    public bool ValidarAccessToken(string token)
    {
        try
        {
            var handler = new JwtSecurityTokenHandler();
            handler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key)),
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidIssuer = _jwt.Issuer,
                ValidAudience = _jwt.Audience,
                ClockSkew = TimeSpan.Zero
            }, out _);

            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> CheckSessionAsync(int userId)
    {
        var refreshTokens = await usuarioRepo.ObtenerTokensActivosPorUsuarioAsync(userId);
        if (!refreshTokens.Any())
            return false;

        if (refreshTokens.Count() > 1)
        {
            var ultimoToken = refreshTokens.OrderByDescending(t => t.CreatedAt).First();
            await usuarioRepo.InvalidarTokensExceptoAsync(userId, ultimoToken.Token);
        }

        return true;
    }

    public Task LogoutAsync(string refreshToken) =>
        usuarioRepo.InvalidateRefreshTokenAsync(refreshToken);

    private static string NormalizeRole(string? nombre) =>
        string.IsNullOrWhiteSpace(nombre) ? "usuario" : nombre.Trim().ToLowerInvariant();
}
