using BlogCoreBack.Application.Common.Exceptions;
using BlogCoreBack.Application.DTOs.Oracion;
using BlogCoreBack.Application.Interfaces;
using BlogCoreBack.Domain.Constants;
using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.Repositories;

namespace BlogCoreBack.Application.Services;

public class OracionService(
    IOracionRepository oracionRepository,
    IAuditoriaService auditoriaService) : IOracionService
{
    public async Task<IEnumerable<OracionPeticionDto>> GetPeticionesAsync(
        int usuarioId,
        string? filtroEstado,
        bool soloMias)
    {
        var items = await oracionRepository.GetPeticionesAsync(usuarioId, filtroEstado, soloMias);
        var result = new List<OracionPeticionDto>();

        foreach (var item in items)
        {
            var total = await oracionRepository.ContarIntercesionesAsync(item.Id);
            var yoIntercedi = await oracionRepository.YaIntercedioAsync(item.Id, usuarioId);
            result.Add(MapPeticion(item, total, yoIntercedi, usuarioId));
        }

        return result;
    }

    public async Task<OracionPeticionDto> CrearPeticionAsync(
        CrearOracionPeticionDto dto, int usuarioId)
    {
        var titulo = dto.Titulo.Trim();
        var contenido = dto.Contenido.Trim();

        if (titulo.Length < 3)
            throw new BusinessRuleException("El título debe tener al menos 3 caracteres.");
        if (contenido.Length < 10)
            throw new BusinessRuleException("La petición debe tener al menos 10 caracteres.");

        var peticion = new OracionPeticion
        {
            UsuarioId = usuarioId,
            Titulo = titulo,
            Contenido = contenido,
            EsPublica = dto.EsPublica,
            Estado = OracionEstados.Activa
        };

        var creada = await oracionRepository.AddAsync(peticion);

        await auditoriaService.RegistrarAsync(
            "OracionPeticion", creada.Id, "Crear", usuarioId, creada.Usuario?.Email ?? "sistema");

        return MapPeticion(creada, 0, false, usuarioId);
    }

    public async Task<OracionPeticionDto> ActualizarEstadoAsync(
        int id, ActualizarEstadoOracionDto dto, int usuarioId)
    {
        var peticion = await oracionRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("petición de oración");

        if (peticion.UsuarioId != usuarioId)
            throw new ForbiddenException("Solo el autor puede actualizar el estado de la petición.");

        if (!OracionEstados.Todos.Contains(dto.Estado))
            throw new BusinessRuleException("Estado no válido.");

        peticion.Estado = dto.Estado;
        peticion.FechaActualizacion = DateTime.UtcNow;

        if (dto.Estado == OracionEstados.Respondida)
        {
            peticion.NotaRespuesta = string.IsNullOrWhiteSpace(dto.NotaRespuesta)
                ? null
                : dto.NotaRespuesta.Trim();
        }

        await oracionRepository.UpdateAsync(peticion);

        var total = await oracionRepository.ContarIntercesionesAsync(peticion.Id);
        var yoIntercedi = await oracionRepository.YaIntercedioAsync(peticion.Id, usuarioId);

        return MapPeticion(peticion, total, yoIntercedi, usuarioId);
    }

    public async Task<OracionPeticionDto> RegistrarIntercesionAsync(int id, int usuarioId)
    {
        var peticion = await oracionRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("petición de oración");

        if (!peticion.EsPublica && peticion.UsuarioId != usuarioId)
            throw new ForbiddenException("No tienes acceso a esta petición privada.");

        if (peticion.Estado == OracionEstados.Respondida)
            throw new ConflictException("Esta petición ya fue marcada como respondida.");

        if (await oracionRepository.YaIntercedioAsync(id, usuarioId))
            throw new ConflictException("Ya registraste tu oración por esta petición.");

        await oracionRepository.AddIntercesionAsync(new OracionIntercesion
        {
            OracionPeticionId = id,
            UsuarioId = usuarioId
        });

        if (peticion.Estado == OracionEstados.Activa)
        {
            peticion.Estado = OracionEstados.EnOracion;
            peticion.FechaActualizacion = DateTime.UtcNow;
            await oracionRepository.UpdateAsync(peticion);
        }

        var total = await oracionRepository.ContarIntercesionesAsync(id);
        return MapPeticion(peticion, total, true, usuarioId);
    }

    public async Task EliminarPeticionAsync(int id, int usuarioId)
    {
        var peticion = await oracionRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("petición de oración");

        if (peticion.UsuarioId != usuarioId)
            throw new ForbiddenException("Solo el autor puede eliminar la petición.");

        if (peticion.Estado != OracionEstados.Activa)
            throw new ConflictException("Solo se pueden eliminar peticiones en estado Activa.");

        await oracionRepository.DeleteAsync(peticion);

        await auditoriaService.RegistrarAsync(
            "OracionPeticion", id, "Eliminar", usuarioId, "sistema");
    }

    private static OracionPeticionDto MapPeticion(
        OracionPeticion peticion,
        int totalOraciones,
        bool yoIntercedi,
        int usuarioId)
    {
        return new OracionPeticionDto
        {
            Id = peticion.Id,
            UsuarioId = peticion.UsuarioId,
            Autor = $"{peticion.Usuario?.FirstName} {peticion.Usuario?.LastName}".Trim(),
            TieneFotoPerfil = peticion.Usuario?.FotoPerfil is { Length: > 0 },
            Titulo = peticion.Titulo,
            Contenido = peticion.Contenido,
            EsPublica = peticion.EsPublica,
            Estado = peticion.Estado,
            FechaCreacion = peticion.FechaCreacion,
            FechaActualizacion = peticion.FechaActualizacion,
            NotaRespuesta = peticion.NotaRespuesta,
            TotalOraciones = totalOraciones,
            YoIntercedi = yoIntercedi,
            EsMia = peticion.UsuarioId == usuarioId
        };
    }
}
