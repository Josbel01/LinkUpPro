using LinkUpPro.Core.Domain.Common.Enums;

namespace LinkUpPro.Core.Application.ViewModels.Publicacion
{
    public class FiltroPublicacionViewModel
    {
        public string? TextoBusqueda { get; set; }
        public TipoContenido? TipoContenidoFiltro { get; set; }
        public DateTime? FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }
        public string? EstadoEdicion { get; set; }
        public List<PublicacionViewModel> Publicaciones { get; set; } = [];
        public GuardarPublicacionViewModel NuevaPublicacion { get; set; } = new()
        {
            Contenido = "",
            TipoContenido = TipoContenido.Imagen,
            Privacidad = Privacidad.SoloAmigos,
            PermiteComentarios = true
        };
    }
}