using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.Repositories;
using BlogCoreBack.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BlogCoreBack.Infrastructure.Repositories
{
    public class UsuarioControlRepository: IUsuarioControlRepository
    {
        private readonly ApplicationDbContext _context;

        public UsuarioControlRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Usuario>> GetAllAsync()
        {
            return await _context.Usuarios
                .Include(u => u.Rol)
                .ToListAsync();
        }

        public async Task<Usuario?> GetByIdAsync(int id)
        {
            return await _context.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<Usuario?> GetByEmailAsync(string email)
        {
            return await _context.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<int> CreateAsync(Usuario usuario)
        {
            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();
            return usuario.Id;
        }

        public async Task<bool> UpdateAsync(Usuario usuario)
        {
            var existing = await _context.Usuarios.FindAsync(usuario.Id);
            if (existing == null) return false;

            if (!ReferenceEquals(existing, usuario))
            {
                _context.Entry(existing).CurrentValues.SetValues(usuario);
            }

            _context.Entry(existing).Property(u => u.FotoPerfil).IsModified = true;
            _context.Entry(existing).Property(u => u.FotoPerfilContentType).IsModified = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Rol>> GetRolesAsync()
        {
            return await _context.Roles
                .AsNoTracking()
                .OrderBy(r => r.Id)
                .ToListAsync();
        }

        public async Task<IEnumerable<Usuario>> GetPendientesRevisionAsync()
        {
            return await _context.Usuarios
                .AsNoTracking()
                .Include(u => u.Rol)
                .Where(u => u.PendienteRevision)
                .OrderByDescending(u => u.FechaRegistro)
                .ToListAsync();
        }

        public async Task<bool> RevisarRegistroAsync(int id, int rolId, string? modificadoPor)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario is null)
                return false;

            var rolExiste = await _context.Roles.AnyAsync(r => r.Id == rolId);
            if (!rolExiste)
                return false;

            usuario.RolId = rolId;
            usuario.PendienteRevision = false;
            usuario.FechaModificacion = DateTime.UtcNow;
            usuario.ModificadoPor = modificadoPor;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
