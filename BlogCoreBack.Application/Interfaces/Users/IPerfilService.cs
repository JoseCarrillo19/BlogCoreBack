namespace BlogCoreBack.Application.Interfaces.Users;

public interface IPerfilService
{
    Task<bool> TieneFotoPerfilAsync(int usuarioId);
    Task<long> ObtenerVersionFotoPerfilAsync(int usuarioId);
    Task<(byte[] Data, string ContentType)?> ObtenerFotoPerfilAsync(int usuarioId);
    Task ActualizarFotoPerfilAsync(int usuarioId, Stream stream, string contentType, long length);
    Task EliminarFotoPerfilAsync(int usuarioId);
}
