using LinkUpPro.Core.Application.DTOs.Usuario;

namespace LinkUpPro.Core.Application.Interfaces.Services
{
    public interface IAccountService
    {
        Task<LoginResponseDto> AutenticarAsync(LoginDto dto, bool mantenerSesion);
        Task CerrarSesionAsync();
        Task<RegistroResponseDto> RegistrarUsuarioAsync(GuardarUsuarioDto dto, string origin);
        Task<UsuarioResponseDto> ActualizarPerfilAsync(GuardarUsuarioDto dto);
        Task<UsuarioResponseDto> CambiarPasswordAsync(CambiarPasswordDto dto);
        Task<UsuarioResponseDto> SolicitarRestablecimientoAsync(SolicitarResetDto dto);
        Task<UsuarioResponseDto> RestablecerPasswordAsync(ResetPasswordDto dto);
        Task<string> ConfirmarCuentaAsync(string userId, string token);
        Task<UsuarioResponseDto> ReenviarActivacionAsync(ReenviarActivacionDto dto);
        Task<UsuarioDto?> ObtenerPorIdAsync(string id);
        Task<UsuarioDto?> ObtenerPorNombreUsuarioAsync(string nombreUsuario);
        Task<List<UsuarioDto>> ObtenerTodosActivosAsync();
        Task<List<UsuarioDto>> ObtenerUsuariosPorIdsAsync(List<string> ids);
    }
}