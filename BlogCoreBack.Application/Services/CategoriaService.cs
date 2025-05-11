using BlogCoreBack.Application.DTOs.Parametrizacion.Categoria;
using BlogCoreBack.Application.Interfaces;
using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.IRepositories;

namespace BlogCoreBack.Application.Services
{
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaRepository _repository;

        public CategoriaService(ICategoriaRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Categoria>> ObtenerTodasAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Categoria?> ObtenerPorIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task CrearAsync(CategoriaCreateDto dto)
        {
            var nueva = new Categoria
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                FechaCreacion = DateTime.UtcNow,
                Activo = true
            };
            await _repository.AddAsync(nueva);
        }

        public async Task ActualizarAsync(CategoriaUpdateDto dto)
        {
            var existente = await _repository.GetByIdAsync(dto.Id);
            if (existente == null) throw new Exception("Categoría no encontrada");

            existente.Nombre = dto.Nombre;
            existente.Descripcion = dto.Descripcion;

            await _repository.UpdateAsync(existente);
        }

        public async Task EliminarAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }

}
