namespace BlogCoreBack.Application.DTOs.Creacion.Comentarios
{
    public class CrearComentarioDto
    {
        public int PublicacionId { get; set; }
        public int UsuarioId { get; set; } 
        public string Contenido { get; set; } = default!;
    }
}
