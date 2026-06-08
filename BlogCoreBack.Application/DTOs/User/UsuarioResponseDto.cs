namespace BlogCoreBack.Application.DTOs.User
{
    public class UsuarioResponseDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;
        public bool Activo { get; set; }
        public int RolId { get; set; }
        public string RolNombre { get; set; } = default!;
        public DateTime FechaRegistro { get; set; }
        public bool PendienteRevision { get; set; }
    }
}
