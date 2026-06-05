using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using BlogCoreBack.Application.Common.Helpers;
using BlogCoreBack.Application.Abstractions.Security;
using BlogCoreBack.Application.DTOs.Creacion;
using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.Repositories;

using BlogCoreBack.Application.Interfaces;
using BlogCoreBack.Application.Interfaces.Creacion;
namespace BlogCoreBack.Application.Services.Creacion;

public class EventoService(
    IEventoRepository repo,
    IPlatformRepository platformRepository,
    IAuditoriaService auditoriaService,
    ICurrentUserService currentUser) : IEventoService
{
	public async Task<IEnumerable<EventoResponseDto>> GetAllAsync() =>
		await GetAllParaUsuarioAsync(null);

	public async Task<IEnumerable<EventoResponseDto>> GetAllParaUsuarioAsync(int? usuarioId)
	{
		var eventos = await repo.GetAllAsync();
	 var result = new List<EventoResponseDto>();
		foreach (var e in eventos)
			result.Add(await MapEventoAsync(e, usuarioId));
		return result;
	}

	private async Task<EventoResponseDto> MapEventoAsync(Evento e, int? usuarioId)
	{
		var total = await platformRepository.ContarAsistentesEventoAsync(e.Id);
		var yoAsisto = usuarioId.HasValue &&
			await platformRepository.UsuarioAsisteEventoAsync(e.Id, usuarioId.Value);
		var cupoLleno = e.CupoMaximo.HasValue && total >= e.CupoMaximo.Value;

		return new EventoResponseDto
		{
			Id = e.Id,
			Titulo = e.Titulo,
			Descripcion = e.Descripcion,
			Imagen = e.Imagen is { Length: > 0 }
				? $"data:image/png;base64,{Convert.ToBase64String(e.Imagen)}"
				: null,
			CreadoPor = e.CreadoPor,
			ModificadoPor = e.ModificadoPor,
			FechaCreacion = e.FechaCreacion,
			FechaEvento = e.FechaEvento,
			FechaModificacion = e.FechaModificacion,
			CupoMaximo = e.CupoMaximo,
			Ubicacion = e.Ubicacion,
			TotalAsistentes = total,
			YoAsisto = yoAsisto,
			CupoLleno = cupoLleno
		};
	}

	public async Task<IEnumerable<EventoResponseDto>> GetByFechaAsync(DateTime fecha)
	{
		var list = new List<EventoResponseDto>();
		foreach (var e in await repo.GetByFechaAsync(fecha))
			list.Add(await MapEventoAsync(e, null));
		return list;
	}

	public async Task<EventoResponseDto?> GetByIdAsync(int id)
	{
		var e = await repo.GetByIdAsync(id);
		return e is null ? null : await MapEventoAsync(e, null);
	}

	public async Task<int> CreateAsync(EventoCreateDto dto)
	{
		var imagenBytes = await FileConversionHelper.ToByteArrayAsync(dto.Imagen);
		Evento entity = new Evento
		{
			Titulo = dto.Titulo,
			Descripcion = dto.Descripcion,
			Imagen = imagenBytes,
			CreadoPor = dto.CreadoPor,
			FechaEvento = dto.FechaEvento,
			FechaCreacion = DateTime.UtcNow,
			CupoMaximo = dto.CupoMaximo,
			Ubicacion = dto.Ubicacion
		};
		var id = await repo.CreateAsync(entity);
		await auditoriaService.RegistrarAsync(
			"Evento", id, "Crear",
			currentUser.UserId, dto.CreadoPor);
		return id;
	}

	public async Task<bool> UpdateAsync(EventoEditDto dto)
	{
		Evento existing = await repo.GetByIdAsync(dto.Id);
		if (existing == null)
			return false;

		var imagenBytes = dto.Imagen != null
			? await FileConversionHelper.ToByteArrayAsync(dto.Imagen)
			: existing.Imagen;

		Evento entity = new Evento
		{
			Id = dto.Id,
			Titulo = dto.Titulo,
			Descripcion = dto.Descripcion,
			Imagen = imagenBytes,
			ModificadoPor = dto.ModificadoPor,
			CreadoPor = existing.CreadoPor,
			FechaCreacion = existing.FechaCreacion,
			FechaEvento = dto.FechaEvento,
			FechaModificacion = DateTime.UtcNow,
			CupoMaximo = dto.CupoMaximo ?? existing.CupoMaximo,
			Ubicacion = dto.Ubicacion ?? existing.Ubicacion
		};
		var ok = await repo.UpdateAsync(entity);
		if (ok)
		{
			await auditoriaService.RegistrarAsync(
				"Evento", dto.Id, "Actualizar",
				currentUser.UserId, dto.ModificadoPor);
		}
		return ok;
	}

	public async Task<bool> DeleteAsync(int id)
	{
		var ok = await repo.DeleteAsync(id);
		if (ok)
		{
			await auditoriaService.RegistrarAsync(
				"Evento", id, "Eliminar",
				currentUser.UserId, currentUser.Email ?? "sistema");
		}
		return ok;
	}

	public Task<bool> RegistrarAsistenciaAsync(int eventoId, int usuarioId) =>
		platformRepository.RegistrarAsistenciaEventoAsync(eventoId, usuarioId);

	public Task CancelarAsistenciaAsync(int eventoId, int usuarioId) =>
		platformRepository.CancelarAsistenciaEventoAsync(eventoId, usuarioId);

	public async Task<IEnumerable<EventoAsistenteDto>> ObtenerAsistentesAsync(int eventoId)
	{
		var asistentes = await platformRepository.ListarAsistentesEventoAsync(eventoId);
		return asistentes.Select(a => new EventoAsistenteDto
		{
			UsuarioId = a.UsuarioId,
			Nombre = a.Nombre,
			Apellido = a.Apellido,
			TieneFotoPerfil = a.TieneFotoPerfil
		});
	}

	public async Task<string?> GenerarArchivoIcsAsync(int eventoId)
	{
		var e = await repo.GetByIdAsync(eventoId);
		if (e is null) return null;

		var inicio = e.FechaEvento.ToUniversalTime().ToString("yyyyMMddTHHmmssZ");
		var fin = e.FechaEvento.AddHours(2).ToUniversalTime().ToString("yyyyMMddTHHmmssZ");
		var uid = $"evento-{e.Id}@blogcore";

		return $"""
			BEGIN:VCALENDAR
			VERSION:2.0
			PRODID:-//BlogCore//ES
			BEGIN:VEVENT
			UID:{uid}
			DTSTAMP:{DateTime.UtcNow:yyyyMMddTHHmmssZ}
			DTSTART:{inicio}
			DTEND:{fin}
			SUMMARY:{e.Titulo.Replace("\n", " ")}
			DESCRIPTION:{e.Descripcion.Replace("\n", " ")}
			LOCATION:{e.Ubicacion ?? ""}
			END:VEVENT
			END:VCALENDAR
			""";
	}
}
