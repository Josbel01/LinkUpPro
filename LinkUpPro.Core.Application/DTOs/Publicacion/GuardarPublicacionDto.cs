using LinkUpPro.Core.Domain.Common.Enums;


namespace LinkUpPro.Core.Application.DTOs.Publicacion
{
    public class GuardarPublicacionDto
    {
        public int Id { get; set; }
        public required string UsuarioId { get; set; }
        public required string Contenido { get; set; }
        public required TipoContenido TipoContenido { get; set; }
        public string? ImagenPath { get; set; }
        public string? EnlaceYouTube { get; set; }
        public required Privacidad Privacidad { get; set; }
        public bool PermiteComentarios { get; set; }
    }
}
