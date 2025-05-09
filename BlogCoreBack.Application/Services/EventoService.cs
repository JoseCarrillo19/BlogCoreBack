using BlogCoreBack.Application.DTOs.Creacion;
using BlogCoreBack.Application.Interfaces;
using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.IRepositories;

namespace BlogCoreBack.Application.Services
{
    public class EventoService(IEventoRepository repo) : IEventoService
    {
        private readonly IEventoRepository _repo = repo;

        public async Task<IEnumerable<EventoResponseDto>> GetAllAsync()
        {
            var data = await _repo.GetAllAsync();
            return data.Select(e => new EventoResponseDto
            {
                Id = e.Id,
                Titulo = e.Titulo,
                Descripcion = e.Descripcion,
                Imagen = e.Imagen != null ? $"data:image/png;base64,{Convert.ToBase64String(e.Imagen)}" : null,
                CreadoPor = e.CreadoPor,
                ModificadoPor = e.ModificadoPor,
                FechaCreacion = e.FechaCreacion,
                FechaEvento = e.FechaEvento,
                FechaModificacion = e.FechaModificacion
            });
        }

        public async Task<IEnumerable<EventoResponseDto>> GetByFechaAsync(DateTime fecha)
        {
            var data = await _repo.GetByFechaAsync(fecha);
            return data.Select(e => new EventoResponseDto
            {
                Id = e.Id,
                Titulo = e.Titulo,
                Descripcion = e.Descripcion,
                Imagen = e.Imagen != null ? $"data:image/png;base64,{Convert.ToBase64String(e.Imagen)}" : null,
                CreadoPor = e.CreadoPor,
                ModificadoPor = e.ModificadoPor,
                FechaCreacion = e.FechaCreacion,
                FechaEvento = e.FechaEvento,
                FechaModificacion = e.FechaModificacion
            });
        }


        public async Task<EventoResponseDto?> GetByIdAsync(int id)
        {
            var e = await _repo.GetByIdAsync(id);
            if (e == null) return null;

            return new EventoResponseDto
            {
                Id = e.Id,
                Titulo = e.Titulo,
                Descripcion = e.Descripcion,
                Imagen = e.Imagen != null ? $"data:image/png;base64,{Convert.ToBase64String(e.Imagen)}" : null,
                CreadoPor = e.CreadoPor,
                ModificadoPor = e.ModificadoPor,
                FechaCreacion = e.FechaCreacion,
                FechaEvento = e.FechaEvento,
                FechaModificacion = e.FechaModificacion
            };
        }

        public async Task<int> CreateAsync(EventoCreateDto dto)
        {
            byte[]? imagenBytes = null;

            if (dto.Imagen != null)
            {
                using var ms = new MemoryStream();
                await dto.Imagen.CopyToAsync(ms);
                imagenBytes = ms.ToArray();
            }

            var entity = new Evento
            {
                Titulo = dto.Titulo,
                Descripcion = dto.Descripcion,
                Imagen = imagenBytes,
                CreadoPor = dto.CreadoPor,
                FechaEvento =dto.FechaEvento,
                FechaCreacion = DateTime.UtcNow
            };

            return await _repo.CreateAsync(entity);
        }


        public async Task<bool> UpdateAsync(EventoEditDto dto)
        {
            byte[]? imagenBytes = null;

            if (dto.Imagen != null)
            {
                using var ms = new MemoryStream();
                await dto.Imagen.CopyToAsync(ms);
                imagenBytes = ms.ToArray();
            }
            var e = await _repo.GetByIdAsync(dto.Id);
            var entity = new Evento
            {
                Id = dto.Id,
                Titulo = dto.Titulo,
                Descripcion = dto.Descripcion,
                Imagen = imagenBytes,
                ModificadoPor = dto.ModificadoPor,
                CreadoPor = e!.CreadoPor,
                FechaEvento = dto.FechaEvento,
                FechaModificacion = DateTime.UtcNow
            };

            return await _repo.UpdateAsync(entity);
        }


        public async Task<bool> DeleteAsync(int id)
        {
            return await _repo.DeleteAsync(id);
        }
    }
}
