using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.Repositories;
using BlogCoreBack.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BlogCoreBack.Infrastructure.Repositories
{
    public class AnuncioRepository(ApplicationDbContext context) : IAnuncioRepository
    {
        private readonly ApplicationDbContext _context = context;

        public async Task<IEnumerable<Anuncio>> GetAllAsync()
        {
            return await _context.Anuncios.ToListAsync();
        }

        public async Task<Anuncio?> GetByIdAsync(int id)
        {
            return await _context.Anuncios.FindAsync(id);
        }

        public async Task<int> CreateAsync(Anuncio entity)
        {
            _context.Anuncios.Add(entity);
            await _context.SaveChangesAsync();
            return entity.Id;
        }

        public async Task<bool> UpdateAsync(Anuncio entity)
        {
            var existing = await _context.Anuncios.FindAsync(entity.Id);
            entity.CreadoPor = existing!.CreadoPor;
            if (existing == null) return false;

            _context.Entry(existing).CurrentValues.SetValues(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.Anuncios.FindAsync(id);
            if (entity == null) return false;

            _context.Anuncios.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
