using LinkUpPro.Core.Application.DTOs.Publicacion;


namespace LinkUpPro.Core.Application.Interfaces.Services
{
    public interface IPublicacionService : IGenericService<PublicacionDto>
    {
        Task<List<PublicacionDto>> GetByUsuarioIdAsync(string usuarioId);
        Task<List<PublicacionDto>> GetPublicacionesActivasDeAmigosAsync(string usuarioId, List<string> amigosIds);
        Task<(bool tieneAcceso, string mensaje)> ValidarAccesoAsync(int publicacionId, string usuarioId, List<string> amigosIds);
        Task<PublicacionDto?> GetByIdActivaAsync(int id);
        Task<bool> EliminarLogicoAsync(int id, string usuarioId);
        Task<PublicacionDto?> GuardarAsync(GuardarPublicacionDto dto);
        Task<PublicacionDto?> ActualizarAsync(GuardarPublicacionDto dto);
    }
}
