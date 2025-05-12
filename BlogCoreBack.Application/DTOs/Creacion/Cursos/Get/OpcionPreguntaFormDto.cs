namespace BlogCoreBack.Application.DTOs.Creacion.Cursos.Get
{
    public class OpcionPreguntaFormDto
    {
        public string TextoOpcion { get; set; } = default!;
        public bool EsCorrecta { get; set; }
    }
}
