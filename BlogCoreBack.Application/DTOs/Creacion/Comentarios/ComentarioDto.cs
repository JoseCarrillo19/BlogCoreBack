namespace BlogCoreBack.Application.DTOs.Creacion.Comentarios
{
    public class ComentarioDto
    {
        public int Id { get; set; }
        public string Contenido { get; set; } = default!;
        public string Autor { get; set; } = default!;
        public int UsuarioId { get; set; }
        public DateTime FechaCreacion { get; set; }
        public bool TieneFotoPerfil { get; set; }
    }
}
