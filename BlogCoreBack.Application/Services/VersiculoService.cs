using BlogCoreBack.Application.DTOs.Parametrizacion.Versiculo;
using BlogCoreBack.Application.Interfaces;
using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.IRepositories;

namespace BlogCoreBack.Application.Services
{
    public class VersiculoService : IVersiculoService
    {
        private readonly IVersiculoRepository _repo;

        public VersiculoService(IVersiculoRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<VersiculoDto>> ObtenerTodosAsync()
        {
            var lista = await _repo.ObtenerTodosAsync();
            return lista.Select(v => new VersiculoDto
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
            var nuevo = new Versiculo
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
            var actual = await _repo.ObtenerPorIdAsync(dto.Id);
            if (actual is null) return;

            actual.Cita = dto.Cita;
            actual.Texto = dto.Texto;
            actual.FechaMostrar = dto.FechaMostrar;
            actual.ModificadoPor = dto.ModificadoPor;
            actual.FechaModificacion = DateTime.UtcNow;

            await _repo.EditarAsync(actual);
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

}
