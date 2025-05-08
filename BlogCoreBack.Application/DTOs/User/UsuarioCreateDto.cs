namespace BlogCoreBack.Application.DTOs.User
{
    public class UsuarioCreateDto
    {
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Password { get; set; } = default!;
        public int RolId { get; set; }
        public string PhoneNumber { get; set; } = default!;
    }

}
