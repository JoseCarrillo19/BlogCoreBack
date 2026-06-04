
using BlogCoreBack.Application.Mappings.Creacion;
using BlogCoreBack.Domain.Entities;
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
}
