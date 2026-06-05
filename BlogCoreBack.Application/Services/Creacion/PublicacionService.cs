using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BlogCoreBack.Application.Abstractions.Security;
using BlogCoreBack.Application.Common.Exceptions;
using BlogCoreBack.Application.Common.Helpers;
using BlogCoreBack.Application.Common.Models;
using BlogCoreBack.Application.DTOs.Creacion;
using BlogCoreBack.Application.Interfaces.Creacion;
using BlogCoreBack.Application.Mappings.Creacion;
using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.Repositories;

namespace BlogCoreBack.Application.Services.Creacion;

public class PublicacionService(
    IPublicacionRepository repo,
    ICategoriaRepository categoriaRepository,
    IReaccionRepository reaccionRepository,
    ICurrentUserService currentUser) : IPublicacionService
{
    private const int MaxPageSize = 50;

    public async Task<PagedResult<PublicacionListItemDto>> GetPagedAsync(
        int? categoriaId,
        int page,
        int pageSize)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, MaxPageSize);

        var (items, totalCount) = await repo.GetPagedAsync(categoriaId, page, pageSize);

        HashSet<int>? reaccionesUsuario = null;
        if (currentUser.IsAuthenticated && currentUser.UserId is int userId && items.Count > 0)
        {
            var ids = items.Select(i => i.Id).ToList();
            var reaccionadas = await reaccionRepository.ObtenerPublicacionIdsConReaccionAsync(userId, ids);
            reaccionesUsuario = reaccionadas.ToHashSet();
        }

        return new PagedResult<PublicacionListItemDto>
        {
            Items = items.Select(row =>
            {
                bool? usuarioReacciono = reaccionesUsuario is null
                    ? null
                    : reaccionesUsuario.Contains(row.Id);
                return PublicacionMapper.ToListItemDto(row, usuarioReacciono);
            }),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<IEnumerable<PublicacionResponseDto>> GetAllAsync()
    {
        var publicaciones = await repo.GetAllAsync();
        return publicaciones.Select(PublicacionMapper.ToResponseDto);
    }

    public async Task<PublicacionResponseDto?> GetByIdAsync(int id)
    {
        var publicacion = await repo.GetByIdAsync(id);
        return publicacion is null ? null : PublicacionMapper.ToResponseDto(publicacion);
    }

    public async Task<int> CreateAsync(PublicacionCreateDto dto)
    {
        var imagenBytes = await FileConversionHelper.ToByteArrayAsync(dto.Imagen);
        var documentoBytes = await FileConversionHelper.ToByteArrayAsync(dto.DocumentoPdf);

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
            CreadoPor = currentUser.Email ?? "sistema",
            FechaCreacion = DateTime.UtcNow
        };

        return await repo.CreateAsync(entity);
    }

    public async Task<bool> UpdateAsync(PublicacionEditDto dto)
    {
        var existing = await repo.GetByIdAsync(dto.Id)
            ?? throw new NotFoundException("publicación");

        var imagenBytes = await FileConversionHelper.ToByteArrayAsync(dto.Imagen);
        var documentoBytes = await FileConversionHelper.ToByteArrayAsync(dto.DocumentoPdf);

        var entity = new Publicacion
        {
            Id = dto.Id,
            TituloCorto = dto.TituloCorto,
            TituloLargo = dto.TituloLargo,
            DescripcionCorta = dto.DescripcionCorta,
            DescripcionLarga = dto.DescripcionLarga,
            VideoYoutubeUrl = dto.VideoYoutubeUrl,
            CategoriaId = dto.CategoriaId,
            Imagen = imagenBytes ?? existing.Imagen,
            DocumentoPdf = documentoBytes ?? existing.DocumentoPdf,
            CreadoPor = existing.CreadoPor,
            ModificadoPor = currentUser.Email ?? "sistema",
            FechaCreacion = existing.FechaCreacion,
            FechaModificacion = DateTime.UtcNow
        };

        return await repo.UpdateAsync(entity);
    }

    public Task<bool> DeleteAsync(int id) => repo.DeleteAsync(id);

    public async Task RegistrarVistaAsync(int publicacionId, int usuarioId)
    {
        await repo.RegistrarVistaAsync(new VistaPublicacion
        {
            PublicacionId = publicacionId,
            UsuarioId = usuarioId
        });
    }

    public Task<int> ObtenerTotalVistasAsync(int publicacionId) =>
        repo.ObtenerTotalVistasAsync(publicacionId);

    public Task<byte[]?> GetDocumentoPdfAsync(int id) =>
        repo.GetDocumentoPdfAsync(id);

    public Task<byte[]?> GetImagenAsync(int id) =>
        repo.GetImagenAsync(id);
}
