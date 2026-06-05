using System.Collections.Generic;
using System.Threading.Tasks;
using BlogCoreBack.Application.Common.Models;
using BlogCoreBack.Application.DTOs.Creacion;

namespace BlogCoreBack.Application.Interfaces.Creacion;

public interface IPublicacionService
{
    Task<PagedResult<PublicacionListItemDto>> GetPagedAsync(
        int? categoriaId,
        int page,
        int pageSize);
    Task<PagedResult<PublicacionListItemDto>> GetDestacadasPagedAsync(int page, int pageSize);
    Task<IEnumerable<PublicacionResponseDto>> GetAllAsync();
    Task<PublicacionResponseDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(PublicacionCreateDto dto);
    Task<bool> UpdateAsync(PublicacionEditDto dto);
    Task<bool> DeleteAsync(int id);
    Task RegistrarVistaAsync(int publicacionId, int usuarioId);
    Task<int> ObtenerTotalVistasAsync(int publicacionId);
    Task<byte[]?> GetDocumentoPdfAsync(int id);
    Task<byte[]?> GetImagenAsync(int id);
}
