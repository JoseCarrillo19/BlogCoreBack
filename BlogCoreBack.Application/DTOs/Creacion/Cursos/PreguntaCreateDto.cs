namespace BlogCoreBack.Application.DTOs.Creacion.Cursos
{
    public class PreguntaCreateDto
    {
        public string TextoPregunta { get; set; } = default!;
        public string Tipo { get; set; } = "Multiple";
        public int Orden { get; set; }

        public List<OpcionPreguntaCreateDto> Opciones { get; set; } = new();
    }

}
