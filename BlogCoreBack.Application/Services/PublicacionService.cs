using BlogCoreBack.Application.DTOs.Creacion;
using BlogCoreBack.Application.Interfaces;
using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.IRepositories;

namespace BlogCoreBack.Application.Services
{
    public class PublicacionService : IPublicacionService
    {
        private readonly IPublicacionRepository _repo;

        public PublicacionService(IPublicacionRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<PublicacionResponseDto>> GetAllAsync()
        {
            var data = await _repo.GetAllAsync();

            return data.Select(p => new PublicacionResponseDto
            {
                Id = p.Id,
                TituloCorto = p.TituloCorto,
                TituloLargo = p.TituloLargo,
                DescripcionCorta = p.DescripcionCorta,
                DescripcionLarga = p.DescripcionLarga,
                VideoYoutubeUrl = p.VideoYoutubeUrl,
                Categoria = p.Categoria,
                Imagen = p.Imagen,
                DocumentoPdf = p.DocumentoPdf,
                CreadoPor = p.CreadoPor,
                ModificadoPor = p.ModificadoPor,
                FechaCreacion = p.FechaCreacion,
                FechaModificacion = p.FechaModificacion
            });
        }

        public async Task<PublicacionResponseDto?> GetByIdAsync(int id)
        {
            var p = await _repo.GetByIdAsync(id);
            if (p == null) return null;

            return new PublicacionResponseDto
            {
                Id = p.Id,
                TituloCorto = p.TituloCorto,
                TituloLargo = p.TituloLargo,
                DescripcionCorta = p.DescripcionCorta,
                DescripcionLarga = p.DescripcionLarga,
                VideoYoutubeUrl = p.VideoYoutubeUrl,
                Categoria = p.Categoria,
                Imagen = p.Imagen,
                DocumentoPdf = p.DocumentoPdf,
                CreadoPor = p.CreadoPor,
                ModificadoPor = p.ModificadoPor,
                FechaCreacion = p.FechaCreacion,
                FechaModificacion = p.FechaModificacion
            };
        }

        public async Task<int> CreateAsync(PublicacionCreateDto dto)
        {
            var entity = new Publicacion
            {
                TituloCorto = dto.TituloCorto,
                TituloLargo = dto.TituloLargo,
                DescripcionCorta = dto.DescripcionCorta,
                DescripcionLarga = dto.DescripcionLarga,
                VideoYoutubeUrl = dto.VideoYoutubeUrl,
                Categoria = dto.Categoria,
                Imagen = dto.Imagen,
                DocumentoPdf = dto.DocumentoPdf,
                CreadoPor = dto.CreadoPor,
                FechaCreacion = DateTime.UtcNow
            };

            return await _repo.CreateAsync(entity);
        }

        public async Task<bool> UpdateAsync(PublicacionEditDto dto)
        {
            var entity = new Publicacion
            {
                Id = dto.Id,
                TituloCorto = dto.TituloCorto,
                TituloLargo = dto.TituloLargo,
                DescripcionCorta = dto.DescripcionCorta,
                DescripcionLarga = dto.DescripcionLarga,
                VideoYoutubeUrl = dto.VideoYoutubeUrl,
                Categoria = dto.Categoria,
                Imagen = dto.Imagen,
                DocumentoPdf = dto.DocumentoPdf,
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
