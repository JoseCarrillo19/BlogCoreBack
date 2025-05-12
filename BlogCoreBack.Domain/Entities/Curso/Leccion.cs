namespace BlogCoreBack.Domain.Entities.Curso
{
    public class Leccion
    {
        public int Id { get; set; }
        public int ModuloId { get; set; }
        public string Titulo { get; set; } = default!;
        public string? ContenidoHtml { get; set; }
        public string? VideoUrl { get; set; }
        public byte[]? DocumentoAdjunto { get; set; }
        public int Orden { get; set; }

        public Modulo Modulo { get; set; } = default!;
        public ICollection<Pregunta> Preguntas { get; set; } = new List<Pregunta>();
    }

}
