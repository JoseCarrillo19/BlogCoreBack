namespace BlogCoreBack.Application.DTOs.Creacion.Cursos
{
    public class CursoFinalizacionDto
    {
        public int CursoId { get; set; }
        public int UsuarioId { get; set; }
        public decimal? CalificacionFinal { get; set; }
    }

}
