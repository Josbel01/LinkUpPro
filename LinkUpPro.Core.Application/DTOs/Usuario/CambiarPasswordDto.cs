namespace LinkUpPro.Core.Application.DTOs.Usuario
{
    public class CambiarPasswordDto
    {
        public required string UsuarioId { get; set; }
        public required string PasswordActual { get; set; }
        public required string NuevoPassword { get; set; }
    }
}




