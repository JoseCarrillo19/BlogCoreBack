namespace BlogCoreBack.Application.DTOs.Creacion.Cursos.Get
{
    public class ModuloUsuarioDto
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = default!;
        public string? Descripcion { get; set; }

        public List<LeccionUsuarioDto> Lecciones { get; set; } = [];
    }
}
