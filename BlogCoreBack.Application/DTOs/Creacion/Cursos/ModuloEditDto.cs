namespace BlogCoreBack.Application.DTOs.Creacion.Cursos
{
    public class ModuloEditDto
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = default!;
        public string? Descripcion { get; set; }
        public int Orden { get; set; }

        public List<LeccionEditDto> Lecciones { get; set; } = new();
    }

}
