using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.IRepositories;
using BlogCoreBack.Infrastructure.Datos;
using Microsoft.EntityFrameworkCore;

namespace BlogCoreBack.Infrastructure.Repository
{
    public class ComentarioRepository(ApplicationDbContext context) : IComentarioRepository
    {
        private readonly ApplicationDbContext _context = context;

        public async Task<IEnumerable<Comentario>> GetByPublicacionIdAsync(int publicacionId)
        {
            return await _context.Comentarios
                .Include(c => c.Usuario)
                .Where(c => c.PublicacionId == publicacionId)
                .OrderByDescending(c => c.FechaCreacion)
                .ToListAsync();
        }

        public async Task<Comentario?> GetByIdAsync(int id)
        {
            return await _context.Comentarios.Include(c => c.Usuario).FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Comentario> AddAsync(Comentario comentario)
        {
            _context.Comentarios.Add(comentario);
            await _context.SaveChangesAsync();
            return comentario;
        }

        public async Task UpdateAsync(Comentario comentario)
        {
            _context.Comentarios.Update(comentario);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Comentario comentario)
        {
            _context.Comentarios.Remove(comentario);
            await _context.SaveChangesAsync();
        }
    }
}
