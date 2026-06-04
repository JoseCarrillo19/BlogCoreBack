using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.Repositories;
using BlogCoreBack.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BlogCoreBack.Infrastructure.Repositories
{
    public class VersiculoRepository : IVersiculoRepository
    {
        private readonly ApplicationDbContext _context;

        public VersiculoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Versiculo>> ObtenerTodosAsync()
        {
            return await _context.Versiculos.ToListAsync();
        }

        public async Task<Versiculo?> ObtenerPorIdAsync(int id)
        {
            return await _context.Versiculos.FindAsync(id);
        }

        public async Task CrearAsync(Versiculo versiculo)
        {
            _context.Versiculos.Add(versiculo);
            await _context.SaveChangesAsync();
        }

        public async Task EditarAsync(Versiculo versiculo)
        {
            _context.Versiculos.Update(versiculo);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(int id)
        {
            var versiculo = await _context.Versiculos.FindAsync(id);
            if (versiculo is not null)
            {
                _context.Versiculos.Remove(versiculo);
                await _context.SaveChangesAsync();
            }
        }

        public async Task CambiarEstadoAsync(int id, bool activo)
        {
            var versiculo = await _context.Versiculos.FindAsync(id);
            if (versiculo is not null)
            {
                versiculo.Activo = activo;
                versiculo.FechaModificacion = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }
    }

}
