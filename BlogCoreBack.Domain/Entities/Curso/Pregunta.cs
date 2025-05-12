namespace BlogCoreBack.Domain.Entities.Curso
{
    public class Pregunta
    {
        public int Id { get; set; }
        public int LeccionId { get; set; }
        public string TextoPregunta { get; set; } = default!;
        public string Tipo { get; set; } = "Multiple"; // Multiple, VerdaderoFalso, etc.
        public int Orden { get; set; }

        public Leccion Leccion { get; set; } = default!;
        public ICollection<OpcionPregunta> Opciones { get; set; } = new List<OpcionPregunta>();
    }

}
