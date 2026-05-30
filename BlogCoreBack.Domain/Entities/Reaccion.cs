namespace BlogCoreBack.Domain.Entities
{
    public class Reaccion
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; } = default!;
        public int PublicacionId { get; set; }
        public Publicacion Publicacion { get; set; } = default!;
        public string Tipo { get; set; } = "like"; 
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    }
}
