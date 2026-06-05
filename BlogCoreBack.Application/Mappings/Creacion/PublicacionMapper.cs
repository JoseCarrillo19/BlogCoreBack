using BlogCoreBack.Application.DTOs.Creacion;
using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.ReadModels;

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
        CategoriaId = entity.CategoriaId,
        Imagen = entity.Imagen is { Length: > 0 }
            ? $"data:image/png;base64,{Convert.ToBase64String(entity.Imagen)}"
            : null,
        TieneDocumentoPdf = entity.DocumentoPdf is { Length: > 0 },
        CreadoPor = entity.CreadoPor,
        ModificadoPor = entity.ModificadoPor,
        FechaCreacion = entity.FechaCreacion,
        FechaModificacion = entity.FechaModificacion,
        EsDestacado = entity.EsDestacado,
        TiempoLecturaMinutos = entity.TiempoLecturaMinutos,
        Etiquetas = entity.PublicacionEtiquetas?
            .Select(pe => pe.Etiqueta?.Nombre ?? "")
            .Where(n => n.Length > 0)
            .ToList() ?? []
    };

    public static PublicacionListItemDto ToListItemDto(
        PublicacionListRow row,
        bool? usuarioReacciono = null) => new()
    {
        Id = row.Id,
        TituloCorto = row.TituloCorto,
        DescripcionCorta = row.DescripcionCorta,
        Categoria = row.Categoria,
        CategoriaId = row.CategoriaId,
        CreadoPor = row.CreadoPor,
        FechaCreacion = row.FechaCreacion,
        TieneImagen = row.TieneImagen,
        TieneDocumentoPdf = row.TieneDocumentoPdf,
        ImagenUrl = row.TieneImagen ? $"/api/publicaciones/{row.Id}/imagen" : null,
        TotalReacciones = row.TotalReacciones,
        TotalComentarios = row.TotalComentarios,
        TotalVistas = row.TotalVistas,
        UsuarioReacciono = usuarioReacciono,
        EsDestacado = row.EsDestacado,
        TiempoLecturaMinutos = row.TiempoLecturaMinutos,
        Etiquetas = row.Etiquetas
    };
}
