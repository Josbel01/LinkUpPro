using LinkUpPro.Core.Application.DTOs.Usuario;
using LinkUpPro.Core.Application.ViewModels.Publicacion;

namespace LinkUpPro.Core.Application.ViewModels.Amigos
{
    public class AmigosIndexViewModel
    {
        // Resumen
        public int TotalAmigos { get; set; }
        public int PublicacionesDisponibles { get; set; }

        // Feed de publicaciones de amigos
        public List<PublicacionViewModel> PublicacionesAmigos { get; set; } = [];

        // Filtros del feed
        public string? TextoBusqueda { get; set; }
        public string? AmigoFiltroId { get; set; }
        public int? TipoContenidoFiltro { get; set; }
        public DateTime? FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }
        public string? EstadoEdicion { get; set; }

        // Listado de amigos
        public List<AmigoItemViewModel> Amigos { get; set; } = [];
        public string? BusquedaAmigo { get; set; }

        // Lista de amigos para el filtro del feed
        public List<UsuarioDto> AmigosParaFiltro { get; set; } = [];
    }

    public class AmigoItemViewModel
    {
        public required string Id { get; set; }
        public required string Nombre { get; set; }
        public required string Apellido { get; set; }
        public required string NombreUsuario { get; set; }
        public string? FotoPerfil { get; set; }
        public int AmigosEnComun { get; set; }
        public int AmistadId { get; set; }
    }
}