using BlogCoreBack.Application.DTOs.Parametrizacion.Slider;
using BlogCoreBack.Application.Interfaces;
using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.IRepositories;

namespace BlogCoreBack.Application.Services
{
    public class SliderService(ISliderRepository repo) : ISliderService
    {
        private readonly ISliderRepository _repo = repo;

        public async Task<IEnumerable<SliderResponseDto>> GetAllAsync()
        {
            var sliders = await _repo.GetAllAsync();
            return sliders.Select(s => new SliderResponseDto
            {
                Id = s.Id,
                Nombre = s.Nombre,
                Descripcion = s.Descripcion,
                Imagen = s.Imagen != null ? $"data:image/png;base64,{Convert.ToBase64String(s.Imagen)}" : null,
                Estado = s.Estado,
                Fecha = s.Fecha,
                CreadoPor = s.CreadoPor,
                ModificadoPor = s.ModificadoPor
            });
        }

        public async Task<SliderResponseDto?> GetByIdAsync(int id)
        {
            var s = await _repo.GetByIdAsync(id);
            if (s == null) return null;

            return new SliderResponseDto
            {
                Id = s.Id,
                Nombre = s.Nombre,
                Descripcion = s.Descripcion,
                Imagen = s.Imagen != null ? $"data:image/png;base64,{Convert.ToBase64String(s.Imagen)}" : null,
                Estado = s.Estado,
                Fecha = s.Fecha,
                CreadoPor = s.CreadoPor,
                ModificadoPor = s.ModificadoPor
            };
        }

        public async Task<int> CreateAsync(SliderCreateDto dto)
        {
            byte[]? imagenBytes = null;
            if (dto.Imagen != null)
            {
                using var ms = new MemoryStream();
                await dto.Imagen.CopyToAsync(ms);
                imagenBytes = ms.ToArray();
            }

            var slider = new Slider
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                Imagen = imagenBytes,
                Estado = dto.Estado,
                Fecha = dto.Fecha,
                CreadoPor = dto.CreadoPor
            };

            return await _repo.CreateAsync(slider);
        }

        public async Task<bool> UpdateAsync(SliderEditDto dto)
        {
            byte[]? imagenBytes = null;
            if (dto.Imagen != null)
            {
                using var ms = new MemoryStream();
                await dto.Imagen.CopyToAsync(ms);
                imagenBytes = ms.ToArray();
            }
            var s = await _repo.GetByIdAsync(dto.Id);
            var slider = new Slider
            {
                Id = dto.Id,
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                Imagen = imagenBytes,
                Estado = dto.Estado,
                CreadoPor = s.CreadoPor,
                Fecha = dto.Fecha,
                ModificadoPor = dto.ModificadoPor
            };

            return await _repo.UpdateAsync(slider);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repo.DeleteAsync(id);
        }

        public async Task<bool> ToggleEstadoAsync(SliderToggleEstadoDto dto)
        {
            return await _repo.ToggleEstadoAsync(dto.Id, dto.Estado);
        }
    }
}
