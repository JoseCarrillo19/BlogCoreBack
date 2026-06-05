namespace BlogCoreBack.Domain.Entities
{
    public class Comentario
    {
        public int Id { get; set; }
        public string Contenido { get; set; } = default!;
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        public DateTime? FechaModificacion { get; set; }

        public int PublicacionId { get; set; }
        public Publicacion? Publicacion { get; set; }

        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }

        public bool Aprobado { get; set; }
        public DateTime? FechaAprobacion { get; set; }
        public int? AprobadoPorUsuarioId { get; set; }
    }
}
