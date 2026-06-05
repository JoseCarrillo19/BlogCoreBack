using BlogCoreBack.Domain.Entities;

namespace BlogCoreBack.Domain.Repositories;

public interface IOracionRepository
{
    Task<IEnumerable<OracionPeticion>> GetPeticionesAsync(
        int usuarioId,
        string? filtroEstado,
        bool soloMias);
    Task<OracionPeticion?> GetByIdAsync(int id);
    Task<OracionPeticion> AddAsync(OracionPeticion peticion);
    Task UpdateAsync(OracionPeticion peticion);
    Task DeleteAsync(OracionPeticion peticion);
    Task<bool> YaIntercedioAsync(int peticionId, int usuarioId);
    Task AddIntercesionAsync(OracionIntercesion intercesion);
    Task<int> ContarIntercesionesAsync(int peticionId);
}
