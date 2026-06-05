namespace BlogCoreBack.Application.Interfaces;

public interface IAuditoriaService
{
    Task RegistrarAsync(string entidad, int entidadId, string accion, int? usuarioId, string usuarioNombre);
}
