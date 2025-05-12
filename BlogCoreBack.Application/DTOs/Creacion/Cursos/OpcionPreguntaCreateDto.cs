namespace BlogCoreBack.Application.DTOs.Creacion.Cursos
{
    public class OpcionPreguntaCreateDto
    {
        public string TextoOpcion { get; set; } = default!;
        public bool EsCorrecta { get; set; }
    }
}
