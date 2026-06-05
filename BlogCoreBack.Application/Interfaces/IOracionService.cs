using BlogCoreBack.Application.DTOs.Oracion;

namespace BlogCoreBack.Application.Interfaces;

public interface IOracionService
{
    Task<IEnumerable<OracionPeticionDto>> GetPeticionesAsync(
        int usuarioId,
        string? filtroEstado,
        bool soloMias);
    Task<OracionPeticionDto> CrearPeticionAsync(CrearOracionPeticionDto dto, int usuarioId);
    Task<OracionPeticionDto> ActualizarEstadoAsync(
        int id, ActualizarEstadoOracionDto dto, int usuarioId);
    Task<OracionPeticionDto> RegistrarIntercesionAsync(int id, int usuarioId);
    Task EliminarPeticionAsync(int id, int usuarioId);
}
