using LinkUpPro.Core.Application.DTOs.SolicitudAmistad;

namespace LinkUpPro.Core.Application.Interfaces.Services
{
    public interface ISolicitudAmistadService
    {
        Task<SolicitudAmistadDto?> EnviarSolicitudAsync(string emisorId, string receptorId);
        Task<(bool exito, string mensaje)> AceptarSolicitudAsync(int solicitudId, string receptorId);
        Task<(bool exito, string mensaje)> RechazarSolicitudAsync(int solicitudId, string receptorId);
        Task<(bool exito, string mensaje)> CancelarSolicitudAsync(int solicitudId, string emisorId);
        Task<bool> OcultarDelHistorialAsync(int solicitudId, string emisorId);
        Task<List<SolicitudAmistadDto>> GetPendientesRecibidosAsync(string receptorId);
        Task<List<SolicitudAmistadDto>> GetEnviadasAsync(string emisorId);
        Task<int> ContarPendientesRecibidosAsync(string receptorId);
        Task<bool> ExisteSolicitudPendienteAsync(string usuarioUnoId, string usuarioDosId);
        Task<List<string>> ObtenerUsuariosDisponiblesAsync(string usuarioId, List<string> amigosIds);
    }
}
