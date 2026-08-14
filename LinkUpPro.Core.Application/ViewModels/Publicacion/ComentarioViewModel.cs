

namespace LinkUpPro.Core.Application.ViewModels.Publicacion
{
    public class ComentarioViewModel
    {
        public int Id { get; set; }
        public required string UsuarioId { get; set; }
        public int PublicacionId { get; set; }
        public int? ComentarioPadreId { get; set; }
        public required string Contenido { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
        public bool Eliminado { get; set; }
        public bool Editado => FechaModificacion.HasValue && !Eliminado;

        // Datos del autor
        public string? NombreUsuario { get; set; }
        public string? FotoPerfil { get; set; }

        // Respuestas anidadas
        public List<ComentarioViewModel> Respuestas { get; set; } = [];

        // Para responder
        public string? NuevaRespuesta { get; set; }
    }
}
