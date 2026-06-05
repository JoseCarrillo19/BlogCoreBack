using BlogCoreBack.Application.Interfaces;
using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.Repositories;

namespace BlogCoreBack.Application.Services;

public class AuditoriaService(IPlatformRepository platformRepository) : IAuditoriaService
{
    public Task RegistrarAsync(
        string entidad,
        int entidadId,
        string accion,
        int? usuarioId,
        string usuarioNombre) =>
        platformRepository.RegistrarAuditoriaAsync(new RegistroAuditoria
        {
            Entidad = entidad,
            EntidadId = entidadId,
            Accion = accion,
            UsuarioId = usuarioId,
            UsuarioNombre = string.IsNullOrWhiteSpace(usuarioNombre) ? "sistema" : usuarioNombre,
            FechaUtc = DateTime.UtcNow
        });
}
