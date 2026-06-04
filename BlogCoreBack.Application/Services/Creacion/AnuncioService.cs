using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BlogCoreBack.Application.DTOs.Creacion;

using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.Repositories;

using BlogCoreBack.Application.Interfaces.Creacion;
namespace BlogCoreBack.Application.Services.Creacion;

public class AnuncioService : IAnuncioService
{
	private readonly IAnuncioRepository _repo;

	public AnuncioService(IAnuncioRepository repo)
	{
		_repo = repo;
	}

	public async Task<IEnumerable<AnuncioResponseDto>> GetAllAsync()
	{
		return (await _repo.GetAllAsync()).Select((Anuncio a) => new AnuncioResponseDto
		{
			Id = a.Id,
			Titulo = a.Titulo,
			Descripcion = a.Descripcion,
			FechaInicio = a.FechaInicio,
			FechaFin = a.FechaFin,
			CreadoPor = a.CreadoPor,
			ModificadoPor = a.ModificadoPor,
			FechaCreacion = a.FechaCreacion,
			FechaModificacion = a.FechaModificacion
		});
	}

	public async Task<AnuncioResponseDto?> GetByIdAsync(int id)
	{
		Anuncio a = await _repo.GetByIdAsync(id);
		if (a == null)
		{
			return null;
		}
		return new AnuncioResponseDto
		{
			Id = a.Id,
			Titulo = a.Titulo,
			Descripcion = a.Descripcion,
			FechaInicio = a.FechaInicio,
			FechaFin = a.FechaFin,
			CreadoPor = a.CreadoPor,
			ModificadoPor = a.ModificadoPor,
			FechaCreacion = a.FechaCreacion,
			FechaModificacion = a.FechaModificacion
		};
	}

	public async Task<int> CreateAsync(AnuncioCreateDto dto)
	{
		Anuncio entity = new Anuncio
		{
			Titulo = dto.Titulo,
			Descripcion = dto.Descripcion,
			FechaInicio = dto.FechaInicio,
			FechaFin = dto.FechaFin,
			CreadoPor = dto.CreadoPor,
			FechaCreacion = DateTime.UtcNow
		};
		return await _repo.CreateAsync(entity);
	}

	public async Task<bool> UpdateAsync(AnuncioEditDto dto)
	{
		Anuncio entity = new Anuncio
		{
			Id = dto.Id,
			Titulo = dto.Titulo,
			Descripcion = dto.Descripcion,
			FechaInicio = dto.FechaInicio,
			FechaFin = dto.FechaFin,
			ModificadoPor = dto.ModificadoPor,
			FechaModificacion = DateTime.UtcNow
		};
		return await _repo.UpdateAsync(entity);
	}

	public async Task<bool> DeleteAsync(int id)
	{
		return await _repo.DeleteAsync(id);
	}
}
