namespace BlogCoreBack.Application.DTOs.Creacion.Cursos
{
    public class ModuloCreateDto
    {
        public string Titulo { get; set; } = default!;
        public string? Descripcion { get; set; }
        public int Orden { get; set; }

        public List<LeccionCreateDto> Lecciones { get; set; } = new();
    }

}
