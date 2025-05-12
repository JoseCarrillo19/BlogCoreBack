namespace BlogCoreBack.Application.DTOs.Creacion.Cursos.Get
{
    public class OpcionPreguntaUsuarioDto
    {
        public string TextoOpcion { get; set; } = default!;
        public bool EsCorrecta { get; set; }
    }
}
