namespace BlogCoreBack.Application.DTOs.Creacion.Cursos.Get
{
    public class CursoUsuarioDetalleDto
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = default!;
        public string DescripcionLarga { get; set; } = default!;
        public string? VideoIntroUrl { get; set; }
        public string? ImagenBase64 { get; set; }
        public CursoProgresoEstadoDto? Progreso { get; set; }

        public List<ModuloUsuarioDto> Modulos { get; set; } = [];
    }
}
