using LinkUpPro.Core.Application.DTOs.Reaccion;
using LinkUpPro.Core.Domain.Common.Enums;


namespace LinkUpPro.Core.Application.Interfaces.Services
{
    public interface IReaccionService : IGenericService<ReaccionDto>
    {
        Task<ReaccionDto?> GetByUsuarioYPublicacionAsync(string usuarioId, int publicacionId);
        Task<ReaccionDto?> RegistrarOActualizarAsync(string usuarioId, int publicacionId, TipoReaccion tipo);
        Task<bool> EliminarReaccionAsync(string usuarioId, int publicacionId);
        Task<int> ContarMeGustaAsync(int publicacionId);
        Task<int> ContarNoMeGustaAsync(int publicacionId);
    }
}
