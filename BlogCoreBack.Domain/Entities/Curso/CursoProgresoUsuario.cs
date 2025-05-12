namespace BlogCoreBack.Domain.Entities.Curso
{
    public class CursoProgresoUsuario
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public int CursoId { get; set; }
        public int? ModuloActualId { get; set; }
        public int? LeccionActualId { get; set; }
        public int PorcentajeCompletado { get; set; }
        public decimal? CalificacionFinal { get; set; }
        public DateTime FechaInicio { get; set; } = DateTime.UtcNow;
        public DateTime? FechaFinalizacion { get; set; }
        public string Estado { get; set; } = "En Progreso"; // "En Progreso" / "Completado"

        public Usuario Usuario { get; set; } = default!;
        public Curso Curso { get; set; } = default!;
    }

}
