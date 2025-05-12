namespace BlogCoreBack.Application.DTOs.Creacion.Cursos
{
    public class PreguntaEditDto
    {
        public int Id { get; set; }
        public string TextoPregunta { get; set; } = default!;
        public string Tipo { get; set; } = "Multiple";
        public int Orden { get; set; }

        public List<OpcionPreguntaEditDto> Opciones { get; set; } = new();
    }

}
