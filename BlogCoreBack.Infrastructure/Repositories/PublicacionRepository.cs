using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.Repositories;
using BlogCoreBack.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BlogCoreBack.Infrastructure.Repositories
{
    public class PublicacionRepository(ApplicationDbContext context) : IPublicacionRepository
    {
        private readonly ApplicationDbContext _context = context;

        public async Task<IEnumerable<Publicacion>> GetAllAsync()
        {
            return await _context.Publicaciones
                .Include(p => p.Categoria)
                .ToListAsync();
        }

        public async Task<Publicacion?> GetByIdAsync(int id)
        {
            return await _context.Publicaciones
             .Include(p => p.Categoria)
             .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<int> CreateAsync(Publicacion entity)
        {
            _context.Publicaciones.Add(entity);
            await _context.SaveChangesAsync();
            return entity.Id;
        }

        public async Task<bool> UpdateAsync(Publicacion entity)
        {
            var original = await _context.Publicaciones.FindAsync(entity.Id);
            if (original == null) return false;

            _context.Entry(original).CurrentValues.SetValues(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.Publicaciones.FindAsync(id);
            if (entity == null) return false;

            _context.Publicaciones.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task RegistrarVistaAsync(VistaPublicacion vista)
        {
            _context.VistaPublicaciones.Add(vista);
            await _context.SaveChangesAsync();
        }

        public async Task<int> ObtenerTotalVistasAsync(int publicacionId)
        {
            return await _context.VistaPublicaciones
                .CountAsync(v => v.PublicacionId == publicacionId);
        }

        public async Task<byte[]?> GetDocumentoPdfAsync(int id)
        {
            return await _context.Publicaciones
                .AsNoTracking()
                .Where(p => p.Id == id)
                .Select(p => p.DocumentoPdf)
                .FirstOrDefaultAsync();
        }
    }
}
