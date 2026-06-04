using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using BlogCoreBack.Application.Common.Helpers;
using BlogCoreBack.Application.DTOs.Creacion;
using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.Repositories;

using BlogCoreBack.Application.Interfaces.Creacion;
namespace BlogCoreBack.Application.Services.Creacion;

public class EventoService(IEventoRepository repo) : IEventoService
{
	private readonly IEventoRepository _repo = repo;

	public async Task<IEnumerable<EventoResponseDto>> GetAllAsync()
	{
		return (await repo.GetAllAsync()).Select((Evento e) => new EventoResponseDto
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
			FechaModificacion = e.FechaModificacion
		});
	}

	public async Task<IEnumerable<EventoResponseDto>> GetByFechaAsync(DateTime fecha)
	{
		return (await repo.GetByFechaAsync(fecha)).Select((Evento e) => new EventoResponseDto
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
			FechaModificacion = e.FechaModificacion
		});
	}

	public async Task<EventoResponseDto?> GetByIdAsync(int id)
	{
		Evento e = await repo.GetByIdAsync(id);
		if (e == null)
		{
			return null;
		}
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
			FechaModificacion = e.FechaModificacion
		};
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
			FechaCreacion = DateTime.UtcNow
		};
		return await repo.CreateAsync(entity);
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
			FechaModificacion = DateTime.UtcNow
		};
		return await repo.UpdateAsync(entity);
	}

	public async Task<bool> DeleteAsync(int id)
	{
		return await repo.DeleteAsync(id);
	}
}
