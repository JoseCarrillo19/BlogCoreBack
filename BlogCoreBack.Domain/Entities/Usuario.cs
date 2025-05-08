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

        public Rol? Rol { get; set; }
    }

}
