using LinkUpPro.Core.Domain.Common.Enums;


namespace LinkUpPro.Core.Application.DTOs.Notificacion
{
    public class NotificacionDto
    {
        public int Id { get; set; }
        public required string UsuarioDestinatarioId { get; set; }
        public required string UsuarioEmisorId { get; set; }
        public required TipoNotificacion TipoNotificacion { get; set; }
        public required int PublicacionId { get; set; }
        public int? ComentarioId { get; set; }
        public bool Leida { get; set; }
        public DateTime FechaCreacion { get; set; }

        // Datos del emisor (se llenan en el servicio)
        public string? EmisorNombreUsuario { get; set; }
        public string? EmisorFotoPerfil { get; set; }
    }
}
