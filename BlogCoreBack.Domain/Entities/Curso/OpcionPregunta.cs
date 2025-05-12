namespace BlogCoreBack.Domain.Entities.Curso
{
    public class OpcionPregunta
    {
        public int Id { get; set; }
        public int PreguntaId { get; set; }
        public string TextoOpcion { get; set; } = default!;
        public bool EsCorrecta { get; set; }

        public Pregunta Pregunta { get; set; } = default!;
    }

}
