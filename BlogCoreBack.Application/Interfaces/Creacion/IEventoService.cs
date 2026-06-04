using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BlogCoreBack.Application.DTOs.Creacion;

namespace BlogCoreBack.Application.Interfaces.Creacion;

public interface IEventoService
{
	Task<IEnumerable<EventoResponseDto>> GetAllAsync();

	Task<EventoResponseDto?> GetByIdAsync(int id);

	Task<int> CreateAsync(EventoCreateDto dto);

	Task<bool> UpdateAsync(EventoEditDto dto);

	Task<bool> DeleteAsync(int id);

	Task<IEnumerable<EventoResponseDto>> GetByFechaAsync(DateTime fecha);
}
