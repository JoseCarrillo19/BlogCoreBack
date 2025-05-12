namespace BlogCoreBack.Application.DTOs.Creacion.Cursos.Get
{
    public class ModuloFormDto
    {
        public string Titulo { get; set; } = default!;
        public string? Descripcion { get; set; }
        public int Orden { get; set; }
        public List<LeccionFormDto> Lecciones { get; set; } = new();
    }
}
