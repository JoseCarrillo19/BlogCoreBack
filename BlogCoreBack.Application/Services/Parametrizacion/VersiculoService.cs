using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BlogCoreBack.Application.DTOs.Parametrizacion.Versiculo;

using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.Repositories;

using BlogCoreBack.Application.Interfaces.Parametrizacion;
namespace BlogCoreBack.Application.Services.Parametrizacion;

public class VersiculoService : IVersiculoService
{
	private readonly IVersiculoRepository _repo;

	public VersiculoService(IVersiculoRepository repo)
	{
		_repo = repo;
	}

	public async Task<List<VersiculoDto>> ObtenerTodosAsync()
	{
		return (await _repo.ObtenerTodosAsync()).Select((Versiculo v) => new VersiculoDto
		{
			Id = v.Id,
			Cita = v.Cita,
			Texto = v.Texto,
			FechaMostrar = v.FechaMostrar,
			Activo = v.Activo
		}).ToList();
	}

	public async Task CrearAsync(CrearVersiculoDto dto)
	{
		Versiculo nuevo = new Versiculo
		{
			Cita = dto.Cita,
			Texto = dto.Texto,
			FechaMostrar = dto.FechaMostrar,
			CreadoPor = dto.CreadoPor
		};
		await _repo.CrearAsync(nuevo);
	}

	public async Task EditarAsync(EditarVersiculoDto dto)
	{
		Versiculo actual = await _repo.ObtenerPorIdAsync(dto.Id);
		if (actual != null)
		{
			actual.Cita = dto.Cita;
			actual.Texto = dto.Texto;
			actual.FechaMostrar = dto.FechaMostrar;
			actual.ModificadoPor = dto.ModificadoPor;
			actual.FechaModificacion = DateTime.UtcNow;
			await _repo.EditarAsync(actual);
		}
	}

	public async Task EliminarAsync(int id)
	{
		await _repo.EliminarAsync(id);
	}

	public async Task CambiarEstadoAsync(int id, bool activo)
	{
		await _repo.CambiarEstadoAsync(id, activo);
	}
}
