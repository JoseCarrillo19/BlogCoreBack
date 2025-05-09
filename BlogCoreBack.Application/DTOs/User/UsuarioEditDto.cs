namespace BlogCoreBack.Application.DTOs.User
{
    public class UsuarioEditDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public int RolId { get; set; }
        public string PhoneNumber { get; set; } = default!;
        public bool Activo { get; set; }

        public string? ModificadoPor { get; set; }
    }
}
