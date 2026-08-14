using LinkUpPro.Core.Application.DTOs.Amistad;


namespace LinkUpPro.Core.Application.Interfaces.Services
{
    public interface IAmistadService
    {
        Task<bool> SonAmigosAsync(string usuarioUnoId, string usuarioDosId);
        Task<List<string>> ObtenerAmigosIdsAsync(string usuarioId);
        Task<AmistadDto?> ObtenerAmistadAsync(string usuarioUnoId, string usuarioDosId);
        Task<bool> EliminarAmistadAsync(int amistadId, string usuarioId);
        Task<AmistadDto?> CrearOReactivarAsync(string usuarioUnoId, string usuarioDosId);
        Task<int> ContarAmigosEnComunAsync(string usuarioUnoId, string usuarioDosId);
        Task<List<string>> ObtenerAmigosEnComunIdsAsync(string usuarioUnoId, string usuarioDosId);
    }
}
