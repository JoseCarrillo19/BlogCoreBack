namespace BlogCoreBack.Application.DTOs.User
{
    public class UsuarioUpdateEstadoDto
    {
        public int Id { get; set; }
        public bool Activo { get; set; }
        public string? ModificadoPor { get; set; }
    }
}
