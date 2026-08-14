namespace LinkUpPro.Core.Application.DTOs.Comentario
{
    public class ComentarioDto
    {
        public int Id { get; set; }
        public required string UsuarioId { get; set; }
        public required int PublicacionId { get; set; }
        public int? ComentarioPadreId { get; set; }
        public required string Contenido { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
        public bool Eliminado { get; set; }
    }
}
