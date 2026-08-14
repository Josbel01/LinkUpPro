namespace LinkUpPro.Core.Application.DTOs.Usuario
{
    public class LoginDto
    {
        public required string NombreUsuario { get; set; }
        public required string Password { get; set; }
    }
}