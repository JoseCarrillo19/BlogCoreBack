using BlogCoreBack.Application.DTOs.Parametrizacion.Categoria;
using BlogCoreBack.Domain.Entities;

namespace BlogCoreBack.Application.Interfaces
{
    public interface ICategoriaService
    {
        Task<List<Categoria>> ObtenerTodasAsync();
        Task<Categoria?> ObtenerPorIdAsync(int id);
        Task CrearAsync(CategoriaCreateDto dto);
        Task ActualizarAsync(CategoriaUpdateDto dto);
        Task EliminarAsync(int id);
    }

}
