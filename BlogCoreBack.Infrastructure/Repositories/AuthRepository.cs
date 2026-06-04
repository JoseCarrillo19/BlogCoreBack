using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.Repositories;
using BlogCoreBack.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BlogCoreBack.Infrastructure.Repositories
{
    public class AuthRepository(ApplicationDbContext context) : IAuthRepository
    {
        private readonly ApplicationDbContext _context = context;

        public async Task<Usuario?> GetByEmailAsync(string email)
        {
            return await _context.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task SaveRefreshTokenAsync(int userId, string refreshToken, DateTime expiration)
        {
            _context.RefreshTokens.Add(new RefreshToken
            {
                UsuarioId = userId,
                Token = refreshToken,
                Expiration = expiration,
                IsActive = true
            });

            await _context.SaveChangesAsync();
        }

        public async Task<Usuario?> GetByIdAsync(int id)
        {
            return await _context.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<RefreshToken?> GetRefreshTokenAsync(string refreshToken)
        {
            var colombiaZone = TimeZoneInfo.FindSystemTimeZoneById("America/Bogota");
            var colombiaNow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, colombiaZone);

            return await _context.RefreshTokens
                .FirstOrDefaultAsync(r => r.Token == refreshToken && r.IsActive && r.Expiration > colombiaNow);
        }


        public async Task InvalidateRefreshTokenAsync(string refreshToken)
        {
            var token = await _context.RefreshTokens.FirstOrDefaultAsync(t => t.Token == refreshToken && t.IsActive);
            if (token != null)
            {
                token.IsActive = false;
                _context.RefreshTokens.Update(token);
                await _context.SaveChangesAsync();
            }
        }


        public async Task<IEnumerable<RefreshToken>> ObtenerTokensActivosPorUsuarioAsync(int userId)
        {
            return await _context.RefreshTokens
                .Where(t => t.UsuarioId == userId && t.IsActive)
                .ToListAsync();
        }

        public async Task InvalidarTokensExceptoAsync(int userId, string exceptToken)
        {
            var tokens = await _context.RefreshTokens
                .Where(t => t.UsuarioId == userId && t.Token != exceptToken && t.IsActive)
                .ToListAsync();

            foreach (var token in tokens)
            {
                token.IsActive = false;
            }

            await _context.SaveChangesAsync();
        }
    }
}
