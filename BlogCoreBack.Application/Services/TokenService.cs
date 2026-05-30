using BlogCoreBack.Application.DTOs.Auth;
using BlogCoreBack.Application.Interfaces;
using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.IRepositories;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BlogCoreBack.Application.Services
{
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
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Role, usuario.Rol?.Nombre ?? "Usuario"),
                new Claim(ClaimTypes.Email, usuario.Email)
            };

            //var ahoraColombia = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, ColombiaZone);
            //var expiraAccessToken = ahoraColombia.AddMinutes(1);
            //var expiraRefreshToken = ahoraColombia.AddMinutes(10);

            var expiraAccessToken = DateTime.UtcNow.AddMinutes(50);
            var expiraRefreshToken = DateTime.UtcNow.AddMinutes(60);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: expiraAccessToken,
                signingCredentials: creds
            );

            var accessToken = new JwtSecurityTokenHandler().WriteToken(token);
            var refreshToken = Guid.NewGuid().ToString();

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
                Rol = usuario.Rol?.Nombre ?? "Usuario"
            };
        }



        public async Task<TokenResponse> RefrescarTokenAsync(string refreshToken)
        {
            var colombiaZone = TimeZoneInfo.FindSystemTimeZoneById("America/Bogota");
            var colombiaNow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, colombiaZone);

            var tokenValido = await _usuarioRepo.GetRefreshTokenAsync(refreshToken);
            if (tokenValido == null || tokenValido.Expiration < colombiaNow)
                throw new Exception("Refresh token inválido o expirado");

            var usuario = await _usuarioRepo.GetByIdAsync(tokenValido.UsuarioId);
            return await GenerarTokensAsync(usuario!);
        }

        public bool ValidarAccessToken(string token)
        {
            try
            {
                var handler = new JwtSecurityTokenHandler();
                var key = Encoding.UTF8.GetBytes(_config["Jwt:Key"]!);
                handler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidIssuer = _config["Jwt:Issuer"],
                    ValidAudience = _config["Jwt:Audience"],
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
            var refreshTokens = await _usuarioRepo.ObtenerTokensActivosPorUsuarioAsync(userId);

            if (!refreshTokens.Any())
                return false;

            if (refreshTokens.Count() > 1)
            {
                var ultimoToken = refreshTokens.OrderByDescending(t => t.CreatedAt).First();
                await _usuarioRepo.InvalidarTokensExceptoAsync(userId, ultimoToken.Token);
            }

            return true;
        }

        public async Task LogoutAsync(string refreshToken)
        {
            await _usuarioRepo.InvalidateRefreshTokenAsync(refreshToken);
        }

    }
}
