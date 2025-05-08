using BlogCoreBack.Application.DTOs;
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

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(5),
                signingCredentials: creds
            );

            var accessToken = new JwtSecurityTokenHandler().WriteToken(token);
            var refreshToken = Guid.NewGuid().ToString();

            await _usuarioRepo.SaveRefreshTokenAsync(usuario.Id, refreshToken, DateTime.UtcNow.AddMinutes(10));

            return new TokenResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                FirstName = usuario.FirstName,
                LastName = usuario.LastName,
                Email = usuario.Email,
                Rol = usuario.Rol?.Nombre ?? "Usuario"
            };
        }


        public async Task<TokenResponse> RefrescarTokenAsync(string refreshToken)
        {
            var tokenValido = await _usuarioRepo.GetRefreshTokenAsync(refreshToken);
            if (tokenValido == null || tokenValido.Expiration < DateTime.UtcNow)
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

        public async Task<bool> CheckSessionAsync(string accessToken)
        {
            var handler = new JwtSecurityTokenHandler();
            var tokenValidado = handler.ReadJwtToken(accessToken);

            var userId = int.Parse(tokenValidado.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
            var refreshTokens = await _usuarioRepo.ObtenerTokensActivosPorUsuarioAsync(userId);

            if (refreshTokens.Count() > 1)
            {
                var ultimoToken = refreshTokens.OrderByDescending(t => t.CreatedAt).First();
                await _usuarioRepo.InvalidarTokensExceptoAsync(userId, ultimoToken.Token);
            }

            return true;
        }

    }
}
