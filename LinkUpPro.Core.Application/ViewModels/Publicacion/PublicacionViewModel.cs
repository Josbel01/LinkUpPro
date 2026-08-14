using LinkUpPro.Core.Application.DTOs.Reaccion;
using LinkUpPro.Core.Domain.Common.Enums;

namespace LinkUpPro.Core.Application.ViewModels.Publicacion
{
    public class PublicacionViewModel
    {
        public int Id { get; set; }
        public required string UsuarioId { get; set; }
        public required string Contenido { get; set; }
        public required TipoContenido TipoContenido { get; set; }
        public string? ImagenPath { get; set; }
        public string? EnlaceYouTube { get; set; }
        public string? VideoId { get; set; }
        public required Privacidad Privacidad { get; set; }
        public bool PermiteComentarios { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
        public bool Editada => FechaModificacion.HasValue;

        // Datos del autor
        public string? NombreUsuario { get; set; }
        public string? FotoPerfil { get; set; }
        public string? NombreCompleto { get; set; }

        // Interacciones
        public int TotalMeGusta { get; set; }
        public int TotalNoMeGusta { get; set; }
        public ReaccionDto? ReaccionActual { get; set; }
        public List<ComentarioViewModel> Comentarios { get; set; } = [];

        // Comentario nuevo
        public string? NuevoComentario { get; set; }
    }

    
}