namespace LinkUpPro.Core.Application.DTOs.Usuario
{
    public class RegistroResponseDto
    {
        public required string Id { get; set; }
        public required string NombreUsuario { get; set; }
        public bool HasError { get; set; }
        public required List<string> Errors { get; set; }
    }
}