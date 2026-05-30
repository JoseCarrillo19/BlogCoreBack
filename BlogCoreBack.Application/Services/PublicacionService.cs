using BlogCoreBack.Application.DTOs.Creacion;
using BlogCoreBack.Application.Interfaces;
using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.IRepositories;

namespace BlogCoreBack.Application.Services
{
    public class PublicacionService : IPublicacionService
    {
        private readonly IPublicacionRepository _repo;
        private readonly ICategoriaRepository _categoriaRepository;

        public PublicacionService(IPublicacionRepository repo, ICategoriaRepository categoriaRepository)
        {
            _repo = repo;
            _categoriaRepository = categoriaRepository;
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
                Categoria = p.Categoria?.Nombre ?? "Sin categoría",
                Imagen = p.Imagen != null ? $"data:image/png;base64,{Convert.ToBase64String(p.Imagen)}" : null,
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
                Categoria = p.Categoria?.Nombre ?? "Sin categoría",
                Imagen = p.Imagen != null ? $"data:image/png;base64,{Convert.ToBase64String(p.Imagen)}" : null,
                DocumentoPdf = p.DocumentoPdf,
                CreadoPor = p.CreadoPor,
                ModificadoPor = p.ModificadoPor,
                FechaCreacion = p.FechaCreacion,
                FechaModificacion = p.FechaModificacion
            };
        }

        public async Task<int> CreateAsync(PublicacionCreateDto dto)
        {
            byte[]? imagenBytes = null;
            byte[]? documentoBytes = null;

            if (dto.Imagen != null)
            {
                using var ms = new MemoryStream();
                await dto.Imagen.CopyToAsync(ms);
                imagenBytes = ms.ToArray();
            }

            if (dto.DocumentoPdf != null)
            {
                using var ms = new MemoryStream();
                await dto.DocumentoPdf.CopyToAsync(ms);
                documentoBytes = ms.ToArray();
            }

            var entity = new Publicacion
            {
                TituloCorto = dto.TituloCorto,
                TituloLargo = dto.TituloLargo,
                DescripcionCorta = dto.DescripcionCorta,
                DescripcionLarga = dto.DescripcionLarga,
                VideoYoutubeUrl = dto.VideoYoutubeUrl,
                CategoriaId = dto.CategoriaId,
                Imagen = imagenBytes,
                DocumentoPdf = documentoBytes,
                CreadoPor = dto.CreadoPor,
                FechaCreacion = DateTime.UtcNow
            };

            return await _repo.CreateAsync(entity);
        }


        public async Task<bool> UpdateAsync(PublicacionEditDto dto)
        {
            byte[]? imagenBytes = null;
            byte[]? documentoBytes = null;

            if (dto.Imagen != null)
            {
                using var ms = new MemoryStream();
                await dto.Imagen.CopyToAsync(ms);
                imagenBytes = ms.ToArray();
            }

            if (dto.DocumentoPdf != null)
            {
                using var ms = new MemoryStream();
                await dto.DocumentoPdf.CopyToAsync(ms);
                documentoBytes = ms.ToArray();
            }
            var p = await _repo.GetByIdAsync(dto.Id);
            var entity = new Publicacion
            {
                Id = dto.Id,
                TituloCorto = dto.TituloCorto,
                TituloLargo = dto.TituloLargo,
                DescripcionCorta = dto.DescripcionCorta,
                DescripcionLarga = dto.DescripcionLarga,
                VideoYoutubeUrl = dto.VideoYoutubeUrl,
                CategoriaId = dto.CategoriaId,
                Imagen = imagenBytes,
                CreadoPor = p.CreadoPor,
                DocumentoPdf = documentoBytes,
                ModificadoPor = dto.ModificadoPor,
                FechaModificacion = DateTime.UtcNow
            };

            return await _repo.UpdateAsync(entity);
        }


        public async Task<bool> DeleteAsync(int id)
        {
            return await _repo.DeleteAsync(id);
        }

        public async Task RegistrarVistaAsync(int publicacionId, int? usuarioId = null)
        {
            var vista = new VistaPublicacion
            {
                PublicacionId = publicacionId,
                UsuarioId = usuarioId
            };

            await _repo.RegistrarVistaAsync(vista);
        }

        public async Task<int> ObtenerTotalVistasAsync(int publicacionId)
        {
            return await _repo.ObtenerTotalVistasAsync(publicacionId);
        }
    }
}
