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
    }
}
