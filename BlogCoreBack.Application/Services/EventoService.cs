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
                Imagen = e.Imagen,
                CreadoPor = e.CreadoPor,
                ModificadoPor = e.ModificadoPor,
                FechaCreacion = e.FechaCreacion,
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
                Imagen = e.Imagen,
                CreadoPor = e.CreadoPor,
                ModificadoPor = e.ModificadoPor,
                FechaCreacion = e.FechaCreacion,
                FechaModificacion = e.FechaModificacion
            };
        }

        public async Task<int> CreateAsync(EventoCreateDto dto)
        {
            var entity = new Evento
            {
                Titulo = dto.Titulo,
                Descripcion = dto.Descripcion,
                Imagen = dto.Imagen,
                CreadoPor = dto.CreadoPor,
                FechaCreacion = DateTime.UtcNow
            };

            return await _repo.CreateAsync(entity);
        }

        public async Task<bool> UpdateAsync(EventoEditDto dto)
        {
            var entity = new Evento
            {
                Id = dto.Id,
                Titulo = dto.Titulo,
                Descripcion = dto.Descripcion,
                Imagen = dto.Imagen,
                ModificadoPor = dto.ModificadoPor,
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
