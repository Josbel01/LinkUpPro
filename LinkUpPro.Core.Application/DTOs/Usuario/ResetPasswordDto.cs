namespace LinkUpPro.Core.Application.DTOs.Usuario
{
    public class ResetPasswordDto
    {
        public required string UsuarioId { get; set; }
        public required string Token { get; set; }
        public required string NuevoPassword { get; set; }
    }
}