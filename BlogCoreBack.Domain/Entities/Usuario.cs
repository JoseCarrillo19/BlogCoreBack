namespace BlogCoreBack.Domain.Entities
{
    public class Usuario
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string PasswordHash { get; set; } = default!;
        public int RolId { get; set; }
        public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
        public string PhoneNumber { get; set; } = default!;
        public bool Activo { get; set; } = true;

        public DateTime? FechaModificacion { get; set; }
        public string? ModificadoPor { get; set; }
        public bool PendienteRevision { get; set; }

        public byte[]? FotoPerfil { get; set; }
        public string? FotoPerfilContentType { get; set; }

        public Rol? Rol { get; set; }
    }

}
