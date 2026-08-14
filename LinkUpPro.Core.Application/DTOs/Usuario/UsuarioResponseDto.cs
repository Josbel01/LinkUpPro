namespace LinkUpPro.Core.Application.DTOs.Usuario
{
    public class UsuarioResponseDto
    {
        public bool HasError { get; set; }
        public required List<string> Errors { get; set; }
    }
}