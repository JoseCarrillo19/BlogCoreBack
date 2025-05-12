namespace BlogCoreBack.Application.DTOs.Creacion.Cursos.Get
{
    public class PreguntaUsuarioDto
    {
        public string TextoPregunta { get; set; } = default!;
        public string Tipo { get; set; } = "Multiple";

        public List<OpcionPreguntaUsuarioDto> Opciones { get; set; } = [];
    }
}
