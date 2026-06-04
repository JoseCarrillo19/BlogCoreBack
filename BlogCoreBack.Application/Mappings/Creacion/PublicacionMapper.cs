using BlogCoreBack.Application.DTOs.Creacion;
using BlogCoreBack.Domain.Entities;

namespace BlogCoreBack.Application.Mappings.Creacion;

public static class PublicacionMapper
{
    public static PublicacionResponseDto ToResponseDto(Publicacion entity) => new()
    {
        Id = entity.Id,
        TituloCorto = entity.TituloCorto,
        TituloLargo = entity.TituloLargo,
        DescripcionCorta = entity.DescripcionCorta,
        DescripcionLarga = entity.DescripcionLarga,
        VideoYoutubeUrl = entity.VideoYoutubeUrl,
        Categoria = entity.Categoria?.Nombre ?? "Sin categoría",
        Imagen = entity.Imagen != null
            ? $"data:image/png;base64,{Convert.ToBase64String(entity.Imagen)}"
            : null,
        DocumentoPdf = entity.DocumentoPdf,
        CreadoPor = entity.CreadoPor,
        ModificadoPor = entity.ModificadoPor,
        FechaCreacion = entity.FechaCreacion,
        FechaModificacion = entity.FechaModificacion
    };
}
