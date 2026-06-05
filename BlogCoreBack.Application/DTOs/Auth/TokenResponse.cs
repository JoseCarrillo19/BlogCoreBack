namespace BlogCoreBack.Application.DTOs.Auth
{
    public class TokenResponse
    {
        public int Id { get; set; }
        public string AccessToken { get; set; } = default!;
        public string RefreshToken { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Rol { get; set; } = null!;
        public bool TieneFotoPerfil { get; set; }
        public long FotoPerfilVersion { get; set; }
    }
}
