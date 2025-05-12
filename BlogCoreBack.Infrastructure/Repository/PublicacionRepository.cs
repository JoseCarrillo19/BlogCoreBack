using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.IRepositories;
using BlogCoreBack.Infrastructure.Datos;
using Microsoft.EntityFrameworkCore;

namespace BlogCoreBack.Infrastructure.Repository
{
    public class PublicacionRepository : IPublicacionRepository
    {
        private readonly ApplicationDbContext _context;

        public PublicacionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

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
    }
}
