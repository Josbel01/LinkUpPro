

namespace LinkUpPro.Core.Domain.Entities
{
    public class Comentario
    {
        public int Id { get; set; }
        public required string UsuarioId { get; set; }
        public required int PublicacionId { get; set; }
        public int? ComentarioPadreId { get; set; }
        public required string Contenido { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
        public bool Eliminado { get; set; }

        // Navigation properties
        public Publicacion? Publicacion { get; set; }
        public Comentario? ComentarioPadre { get; set; }
        public ICollection<Comentario>? Respuestas { get; set; }
        public ICollection<Notificacion>? Notificaciones { get; set; }
    }
}
