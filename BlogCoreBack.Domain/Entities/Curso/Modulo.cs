namespace BlogCoreBack.Domain.Entities.Curso
{
    public class Modulo
    {
        public int Id { get; set; }
        public int CursoId { get; set; }
        public string Titulo { get; set; } = default!;
        public string? Descripcion { get; set; }
        public int Orden { get; set; }
        public Curso Curso { get; set; } = default!;
        public ICollection<Leccion> Lecciones { get; set; } = new List<Leccion>();
    }
}
