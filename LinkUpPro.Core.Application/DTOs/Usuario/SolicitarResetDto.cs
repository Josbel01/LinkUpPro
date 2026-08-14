namespace LinkUpPro.Core.Application.DTOs.Usuario
{
    public class SolicitarResetDto
    {
        public required string NombreUsuario { get; set; }
        public required string Origin { get; set; }
    }
}