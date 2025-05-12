namespace BlogCoreBack.Application.DTOs.Creacion.Cursos.Get
{
    public class PreguntaFormDto
    {
        public string TextoPregunta { get; set; } = default!;
        public string Tipo { get; set; } = default!;
        public int Orden { get; set; }
        public List<OpcionPreguntaFormDto> Opciones { get; set; } = new();
    }
}
