using LinkUpPro.Core.Application.DTOs.Usuario;

namespace LinkUpPro.Core.Application.ViewModels.SolicitudAmistad
{
    public class NuevaSolicitudViewModel
    {
        public List<UsuarioDisponibleViewModel> UsuariosDisponibles { get; set; } = [];
        public string? BusquedaNombreUsuario { get; set; }
        public string? UsuarioSeleccionadoId { get; set; }
    }

    public class UsuarioDisponibleViewModel
    {
        public required string Id { get; set; }
        public required string Nombre { get; set; }
        public required string Apellido { get; set; }
        public required string NombreUsuario { get; set; }
        public string? FotoPerfil { get; set; }
        public int AmigosEnComun { get; set; }
    }
}