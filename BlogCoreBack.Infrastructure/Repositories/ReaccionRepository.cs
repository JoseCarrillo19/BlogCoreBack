using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.Repositories;
using BlogCoreBack.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BlogCoreBack.Infrastructure.Repositories
{
    public class ReaccionRepository(ApplicationDbContext context) : IReaccionRepository
    {
        private readonly ApplicationDbContext _context = context;

        public async Task<bool> ExisteReaccionAsync(int usuarioId, int publicacionId)
        {
            return await _context.Reacciones
                .AnyAsync(r => r.UsuarioId == usuarioId && r.PublicacionId == publicacionId);
        }

        public async Task<Reaccion> AgregarReaccionAsync(Reaccion reaccion)
        {
            _context.Reacciones.Add(reaccion);
            await _context.SaveChangesAsync();
            return reaccion;
        }

        public async Task<bool> EliminarReaccionAsync(int usuarioId, int publicacionId)
        {
            var reaccion = await _context.Reacciones
                .FirstOrDefaultAsync(r => r.UsuarioId == usuarioId && r.PublicacionId == publicacionId);

            if (reaccion == null)
                return false;

            _context.Reacciones.Remove(reaccion);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> ContarReaccionesAsync(int publicacionId)
        {
            return await _context.Reacciones
                .CountAsync(r => r.PublicacionId == publicacionId);
        }

        public async Task<IReadOnlyList<int>> ObtenerPublicacionIdsConReaccionAsync(
            int usuarioId,
            IReadOnlyList<int> publicacionIds)
        {
            if (publicacionIds.Count == 0)
            {
                return [];
            }

            return await _context.Reacciones
                .AsNoTracking()
                .Where(r => r.UsuarioId == usuarioId && publicacionIds.Contains(r.PublicacionId))
                .Select(r => r.PublicacionId)
                .ToListAsync();
        }
    }
}
