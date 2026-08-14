

using LinkUpPro.Core.Domain.Common.Enums;

namespace LinkUpPro.Core.Domain.Entities
{
    public class Publicacion
    {
        public int Id { get; set; }
        public required string UsuarioId { get; set; }
        public required string Contenido { get; set; }
        public required TipoContenido? TipoContenido { get; set; }
        public string? ImagenPath { get; set; }
        public string? EnlaceYouTube { get; set; }
        public required Privacidad Privacidad { get; set; }
        public bool PermiteComentarios { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
        public bool Eliminada { get; set; }

        // Navigation properties
        public ICollection<Comentario>? Comentarios { get; set; }
        public ICollection<Reaccion>? Reacciones { get; set; }
        public ICollection<Notificacion>? Notificaciones { get; set; }

    }
}
