namespace BlogCoreBack.Application.DTOs.Creacion.Cursos
{
    public class OpcionPreguntaEditDto
    {
        public int Id { get; set; }
        public string TextoOpcion { get; set; } = default!;
        public bool EsCorrecta { get; set; }
    }

}
