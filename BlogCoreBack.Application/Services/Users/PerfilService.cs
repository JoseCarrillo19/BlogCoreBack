using BlogCoreBack.Application.Common.Exceptions;
using BlogCoreBack.Application.Interfaces.Users;
using BlogCoreBack.Domain.Repositories;

namespace BlogCoreBack.Application.Services.Users;

public class PerfilService(IUsuarioControlRepository usuarioRepository) : IPerfilService
{
    private const long MaxBytes = 2 * 1024 * 1024;

    private static readonly HashSet<string> TiposPermitidos = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg",
        "image/png",
        "image/webp"
    };

    public async Task<bool> TieneFotoPerfilAsync(int usuarioId)
    {
        var usuario = await usuarioRepository.GetByIdAsync(usuarioId);
        return usuario?.FotoPerfil is { Length: > 0 };
    }

    public async Task<long> ObtenerVersionFotoPerfilAsync(int usuarioId)
    {
        var usuario = await usuarioRepository.GetByIdAsync(usuarioId);
        return ObtenerVersionFotoPerfil(usuario);
    }

    public static long ObtenerVersionFotoPerfil(Domain.Entities.Usuario? usuario)
    {
        if (usuario?.FotoPerfil is not { Length: > 0 })
            return 0;

        return usuario.FechaModificacion?.Ticks ?? 0;
    }

    public async Task<(byte[] Data, string ContentType)?> ObtenerFotoPerfilAsync(int usuarioId)
    {
        var usuario = await usuarioRepository.GetByIdAsync(usuarioId);
        if (usuario?.FotoPerfil is not { Length: > 0 } foto)
            return null;

        return (foto, usuario.FotoPerfilContentType ?? "image/jpeg");
    }

    public async Task ActualizarFotoPerfilAsync(
        int usuarioId, Stream stream, string contentType, long length)
    {
        if (!TiposPermitidos.Contains(contentType))
            throw new BusinessRuleException("Solo se permiten imágenes JPG, PNG o WEBP.");

        if (length <= 0 || length > MaxBytes)
            throw new BusinessRuleException("La imagen debe pesar entre 1 byte y 2 MB.");

        var usuario = await usuarioRepository.GetByIdAsync(usuarioId)
            ?? throw new NotFoundException("usuario");

        using var ms = new MemoryStream();
        await stream.CopyToAsync(ms);
        var bytes = ms.ToArray();

        if (bytes.Length == 0 || bytes.Length > MaxBytes)
            throw new BusinessRuleException("La imagen debe pesar entre 1 byte y 2 MB.");

        usuario.FotoPerfil = bytes;
        usuario.FotoPerfilContentType = contentType;
        usuario.FechaModificacion = DateTime.UtcNow;
        await usuarioRepository.UpdateAsync(usuario);
    }

    public async Task EliminarFotoPerfilAsync(int usuarioId)
    {
        var usuario = await usuarioRepository.GetByIdAsync(usuarioId)
            ?? throw new NotFoundException("usuario");

        usuario.FotoPerfil = null;
        usuario.FotoPerfilContentType = null;
        usuario.FechaModificacion = DateTime.UtcNow;
        await usuarioRepository.UpdateAsync(usuario);
    }
}
