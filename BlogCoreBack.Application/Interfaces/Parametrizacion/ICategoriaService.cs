using System.Collections.Generic;
using System.Threading.Tasks;
using BlogCoreBack.Application.DTOs.Parametrizacion.Categoria;
using BlogCoreBack.Domain.Entities;

namespace BlogCoreBack.Application.Interfaces.Parametrizacion;

public interface ICategoriaService
{
	Task<List<Categoria>> ObtenerTodasAsync();

	Task<Categoria?> ObtenerPorIdAsync(int id);

	Task CrearAsync(CategoriaCreateDto dto);

	Task ActualizarAsync(CategoriaUpdateDto dto);

	Task EliminarAsync(int id);
}
