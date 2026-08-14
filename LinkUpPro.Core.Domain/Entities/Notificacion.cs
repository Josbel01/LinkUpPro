

using LinkUpPro.Core.Domain.Common.Enums;

namespace LinkUpPro.Core.Domain.Entities
{
    public class Notificacion
    {
        public int Id { get; set; }
        public required string UsuarioDestinatarioId { get; set; }
        public required string UsuarioEmisorId { get; set; }
        public required TipoNotificacion TipoNotificacion { get; set; }
        public required int PublicacionId { get; set; }
        public int? ComentarioId { get; set; }
        public bool Leida { get; set; }
        public DateTime FechaCreacion { get; set; }

        // Navigation properties
        public Publicacion? Publicacion { get; set; }
        public Comentario? Comentario { get; set; }
    }
}
