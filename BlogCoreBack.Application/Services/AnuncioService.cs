using BlogCoreBack.Application.DTOs.Creacion;
using BlogCoreBack.Application.Interfaces;
using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.IRepositories;

namespace BlogCoreBack.Application.Services
{
    public class AnuncioService : IAnuncioService
    {
        private readonly IAnuncioRepository _repo;

        public AnuncioService(IAnuncioRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<AnuncioResponseDto>> GetAllAsync()
        {
            var data = await _repo.GetAllAsync();
            return data.Select(a => new AnuncioResponseDto
            {
                Id = a.Id,
                Titulo = a.Titulo,
                Descripcion = a.Descripcion,
                FechaInicio = a.FechaInicio,
                FechaFin = a.FechaFin,
                CreadoPor = a.CreadoPor,
                ModificadoPor = a.ModificadoPor,
                FechaCreacion = a.FechaCreacion,
                FechaModificacion = a.FechaModificacion
            });
        }

        public async Task<AnuncioResponseDto?> GetByIdAsync(int id)
        {
            var a = await _repo.GetByIdAsync(id);
            if (a == null) return null;

            return new AnuncioResponseDto
            {
                Id = a.Id,
                Titulo = a.Titulo,
                Descripcion = a.Descripcion,
                FechaInicio = a.FechaInicio,
                FechaFin = a.FechaFin,
                CreadoPor = a.CreadoPor,
                ModificadoPor = a.ModificadoPor,
                FechaCreacion = a.FechaCreacion,
                FechaModificacion = a.FechaModificacion
            };
        }

        public async Task<int> CreateAsync(AnuncioCreateDto dto)
        {
            var entity = new Anuncio
            {
                Titulo = dto.Titulo,
                Descripcion = dto.Descripcion,
                FechaInicio = dto.FechaInicio,
                FechaFin = dto.FechaFin,
                CreadoPor = dto.CreadoPor,
                FechaCreacion = DateTime.UtcNow
            };

            return await _repo.CreateAsync(entity);
        }

        public async Task<bool> UpdateAsync(AnuncioEditDto dto)
        {
            var entity = new Anuncio
            {
                Id = dto.Id,
                Titulo = dto.Titulo,
                Descripcion = dto.Descripcion,
                FechaInicio = dto.FechaInicio,
                FechaFin = dto.FechaFin,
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
