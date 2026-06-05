using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.ReadModels;
using BlogCoreBack.Domain.Repositories;
using BlogCoreBack.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BlogCoreBack.Infrastructure.Repositories
{
    public class PublicacionRepository(ApplicationDbContext context) : IPublicacionRepository
    {
        private readonly ApplicationDbContext _context = context;

        public async Task<IEnumerable<Publicacion>> GetAllAsync()
        {
            return await _context.Publicaciones
                .Include(p => p.Categoria)
                .Include(p => p.PublicacionEtiquetas)
                    .ThenInclude(pe => pe.Etiqueta)
                .ToListAsync();
        }

        public async Task<(IReadOnlyList<PublicacionListRow> Items, int TotalCount)> GetPagedAsync(
            int? categoriaId,
            int page,
            int pageSize)
        {
            var query = _context.Publicaciones.AsNoTracking();

            if (categoriaId.HasValue)
            {
                query = query.Where(p => p.CategoriaId == categoriaId.Value);
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(p => p.EsDestacado)
                .ThenByDescending(p => p.FechaCreacion)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new PublicacionListRow
                {
                    Id = p.Id,
                    TituloCorto = p.TituloCorto,
                    DescripcionCorta = p.DescripcionCorta,
                    CategoriaId = p.CategoriaId,
                    Categoria = p.Categoria != null ? p.Categoria.Nombre : "Sin categoría",
                    CreadoPor = p.CreadoPor,
                    FechaCreacion = p.FechaCreacion,
                    TieneImagen = p.Imagen != null && p.Imagen.Length > 0,
                    TieneDocumentoPdf = p.DocumentoPdf != null && p.DocumentoPdf.Length > 0,
                    TotalReacciones = _context.Reacciones.Count(r => r.PublicacionId == p.Id),
                    TotalComentarios = _context.Comentarios.Count(c => c.PublicacionId == p.Id),
                    TotalVistas = _context.VistaPublicaciones.Count(v => v.PublicacionId == p.Id),
                    EsDestacado = p.EsDestacado,
                    TiempoLecturaMinutos = p.TiempoLecturaMinutos,
                })
                .ToListAsync();

            if (items.Count > 0)
            {
                var ids = items.Select(i => i.Id).ToList();
                var etiquetasPorPub = await _context.PublicacionEtiquetas
                    .Where(pe => ids.Contains(pe.PublicacionId))
                    .Include(pe => pe.Etiqueta)
                    .ToListAsync();

                foreach (var item in items)
                {
                    item.Etiquetas = etiquetasPorPub
                        .Where(pe => pe.PublicacionId == item.Id)
                        .Select(pe => pe.Etiqueta!.Nombre)
                        .ToList();
                }
            }

            return (items, totalCount);
        }

        public async Task<(IReadOnlyList<PublicacionListRow> Items, int TotalCount)> GetDestacadasPagedAsync(
            int page,
            int pageSize)
        {
            var query = _context.Publicaciones
                .AsNoTracking()
                .Where(p => p.EsDestacado);

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(p => p.FechaCreacion)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new PublicacionListRow
                {
                    Id = p.Id,
                    TituloCorto = p.TituloCorto,
                    DescripcionCorta = p.DescripcionCorta,
                    CategoriaId = p.CategoriaId,
                    Categoria = p.Categoria != null ? p.Categoria.Nombre : "Sin categoría",
                    CreadoPor = p.CreadoPor,
                    FechaCreacion = p.FechaCreacion,
                    TieneImagen = p.Imagen != null && p.Imagen.Length > 0,
                    TieneDocumentoPdf = p.DocumentoPdf != null && p.DocumentoPdf.Length > 0,
                    TotalReacciones = _context.Reacciones.Count(r => r.PublicacionId == p.Id),
                    TotalComentarios = _context.Comentarios.Count(c => c.PublicacionId == p.Id),
                    TotalVistas = _context.VistaPublicaciones.Count(v => v.PublicacionId == p.Id),
                    EsDestacado = true,
                    TiempoLecturaMinutos = p.TiempoLecturaMinutos,
                })
                .ToListAsync();

            if (items.Count > 0)
            {
                var ids = items.Select(i => i.Id).ToList();
                var etiquetasPorPub = await _context.PublicacionEtiquetas
                    .Where(pe => ids.Contains(pe.PublicacionId))
                    .Include(pe => pe.Etiqueta)
                    .ToListAsync();

                foreach (var item in items)
                {
                    item.Etiquetas = etiquetasPorPub
                        .Where(pe => pe.PublicacionId == item.Id)
                        .Select(pe => pe.Etiqueta!.Nombre)
                        .ToList();
                }
            }

            return (items, totalCount);
        }

        public async Task<Publicacion?> GetByIdAsync(int id)
        {
            return await _context.Publicaciones
                .Include(p => p.Categoria)
                .Include(p => p.PublicacionEtiquetas)
                    .ThenInclude(pe => pe.Etiqueta)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<int> CreateAsync(Publicacion entity)
        {
            _context.Publicaciones.Add(entity);
            await _context.SaveChangesAsync();
            return entity.Id;
        }

        public async Task<bool> UpdateAsync(Publicacion entity)
        {
            var original = await _context.Publicaciones.FindAsync(entity.Id);
            if (original == null) return false;

            _context.Entry(original).CurrentValues.SetValues(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.Publicaciones.FindAsync(id);
            if (entity == null) return false;

            _context.Publicaciones.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task RegistrarVistaAsync(VistaPublicacion vista)
        {
            _context.VistaPublicaciones.Add(vista);
            await _context.SaveChangesAsync();
        }

        public async Task<int> ObtenerTotalVistasAsync(int publicacionId)
        {
            return await _context.VistaPublicaciones
                .CountAsync(v => v.PublicacionId == publicacionId);
        }

        public async Task<byte[]?> GetDocumentoPdfAsync(int id)
        {
            return await _context.Publicaciones
                .AsNoTracking()
                .Where(p => p.Id == id)
                .Select(p => p.DocumentoPdf)
                .FirstOrDefaultAsync();
        }

        public async Task<byte[]?> GetImagenAsync(int id)
        {
            return await _context.Publicaciones
                .AsNoTracking()
                .Where(p => p.Id == id)
                .Select(p => p.Imagen)
                .FirstOrDefaultAsync();
        }
    }
}
