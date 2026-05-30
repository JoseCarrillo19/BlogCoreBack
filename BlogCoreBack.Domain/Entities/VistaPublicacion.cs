namespace BlogCoreBack.Domain.Entities
{
    public class VistaPublicacion
    {
        public int Id { get; set; }

        public int PublicacionId { get; set; }
        public Publicacion? Publicacion { get; set; }

        public int? UsuarioId { get; set; } 
        public Usuario? Usuario { get; set; }

        public DateTime FechaVista { get; set; } = DateTime.UtcNow;
    }
}
