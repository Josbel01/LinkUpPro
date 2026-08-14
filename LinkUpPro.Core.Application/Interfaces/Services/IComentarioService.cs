using LinkUpPro.Core.Application.DTOs.Comentario;


namespace LinkUpPro.Core.Application.Interfaces.Services
{
    public interface IComentarioService : IGenericService<ComentarioDto>
    {
        Task<List<ComentarioDto>> GetByPublicacionIdAsync(int publicacionId);
        Task<ComentarioDto?> GuardarAsync(GuardarComentarioDto dto);
        Task<bool> EliminarLogicoAsync(int id, string usuarioId);
        Task<ComentarioDto?> ActualizarAsync(GuardarComentarioDto dto);
    }
}
