using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.Repositories;
using BlogCoreBack.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BlogCoreBack.Infrastructure.Repositories
{
    public class SliderRepository(ApplicationDbContext context) : ISliderRepository
    {
        private readonly ApplicationDbContext _context = context;

        public async Task<IEnumerable<Slider>> GetAllAsync()
        {
            return await _context.Sliders
                .AsNoTracking()
                .Select(s => new Slider
                {
                    Id = s.Id,
                    Nombre = s.Nombre,
                    Descripcion = s.Descripcion,
                    Estado = s.Estado,
                    Fecha = s.Fecha,
                    CreadoPor = s.CreadoPor,
                    ModificadoPor = s.ModificadoPor,
                    Imagen = s.Imagen != null && s.Imagen.Length > 0 ? new byte[] { 1 } : null
                })
                .ToListAsync();
        }

        public async Task<Slider?> GetByIdAsync(int id)
        {
            return await _context.Sliders.FindAsync(id);
        }

        public async Task<int> CreateAsync(Slider slider)
        {
            _context.Sliders.Add(slider);
            await _context.SaveChangesAsync();
            return slider.Id;
        }

        public async Task<bool> UpdateAsync(Slider slider)
        {
            var original = await _context.Sliders.FindAsync(slider.Id);
            if (original == null) return false;

            _context.Entry(original).CurrentValues.SetValues(slider);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var slider = await _context.Sliders.FindAsync(id);
            if (slider == null) return false;

            _context.Sliders.Remove(slider);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ToggleEstadoAsync(int id, bool nuevoEstado)
        {
            var slider = await _context.Sliders.FindAsync(id);
            if (slider == null) return false;

            slider.Estado = nuevoEstado;
            slider.Fecha = DateTime.UtcNow;

            _context.Sliders.Update(slider);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<byte[]?> GetImagenAsync(int id)
        {
            return await _context.Sliders
                .AsNoTracking()
                .Where(s => s.Id == id)
                .Select(s => s.Imagen)
                .FirstOrDefaultAsync();
        }
    }
}
