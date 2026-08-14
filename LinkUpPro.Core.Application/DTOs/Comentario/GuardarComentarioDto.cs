namespace LinkUpPro.Core.Application.DTOs.Comentario
{
    public class GuardarComentarioDto
    {
        public int Id { get; set; }
        public required string UsuarioId { get; set; }
        public required int PublicacionId { get; set; }
        public int? ComentarioPadreId { get; set; }
        public required string Contenido { get; set; }
    }
}
