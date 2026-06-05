
using BlogCoreBack.Application.Mappings.Creacion;
using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.ReadModels;
using Xunit;

namespace BlogCoreBack.Test.Application;

public class PublicacionMapperTests
{
    [Fact]
    public void ToResponseDto_NoExponeBytesDelPdf()
    {
        var entity = new Publicacion
        {
            Id = 1,
            TituloCorto = "T",
            TituloLargo = "TL",
            DescripcionCorta = "DC",
            DescripcionLarga = "DL",
            Categoria = new Categoria { Nombre = "General" },
            DocumentoPdf = new byte[] { 1, 2, 3 },
            CreadoPor = "admin@test.com",
            FechaCreacion = DateTime.UtcNow
        };

        var dto = PublicacionMapper.ToResponseDto(entity);

        Assert.True(dto.TieneDocumentoPdf);
    }

    [Fact]
    public void ToListItemDto_NoIncluyeImagenBase64()
    {
        var row = new PublicacionListRow
        {
            Id = 5,
            TituloCorto = "Título",
            DescripcionCorta = "Descripción",
            Categoria = "Devocionales",
            CategoriaId = 2,
            CreadoPor = "admin@test.com",
            FechaCreacion = DateTime.UtcNow,
            TieneImagen = true,
            TieneDocumentoPdf = false,
            TotalReacciones = 3,
            TotalComentarios = 1,
            TotalVistas = 10
        };

        var dto = PublicacionMapper.ToListItemDto(row, usuarioReacciono: true);

        Assert.Equal("/api/publicaciones/5/imagen", dto.ImagenUrl);
        Assert.True(dto.TieneImagen);
        Assert.Equal(3, dto.TotalReacciones);
        Assert.True(dto.UsuarioReacciono);
    }
}
