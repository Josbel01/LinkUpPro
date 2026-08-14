using LinkUpPro.Core.Application.DTOs.Notificacion;


namespace LinkUpPro.Core.Application.Interfaces.Services
{
    public interface INotificacionService
    {
        Task GenerarNotificacionComentarioAsync(string emisorId, int publicacionId, string autorPublicacionId);
        Task GenerarNotificacionRespuestaAsync(string emisorId, int comentarioId, string autorComentarioId, int publicacionId);
        Task GenerarNotificacionReaccionAsync(string emisorId, int publicacionId, string autorPublicacionId);
        Task<List<NotificacionDto>> GetByDestinatarioAsync(string usuarioId);
        Task<int> ContarNoLeidasAsync(string usuarioId);
        Task MarcarComoLeidaAsync(int notificacionId, string usuarioId);
        Task MarcarTodasComoLeidasAsync(string usuarioId);
    }
}
