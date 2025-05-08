namespace BlogCoreBack.Application.DTOs
{
    public class RegisterDTO
    {
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Password { get; set; } = default!;
        public int RolId { get; set; }
    }
}
