using BlogCoreBack.Application.DTOs.Parametrizacion.Versiculo;

namespace BlogCoreBack.Application.Interfaces
{
    public interface IVersiculoService
    {
        Task<List<VersiculoDto>> ObtenerTodosAsync();
        Task CrearAsync(CrearVersiculoDto dto);
        Task EditarAsync(EditarVersiculoDto dto);
        Task EliminarAsync(int id);
        Task CambiarEstadoAsync(int id, bool activo);
    }

}
