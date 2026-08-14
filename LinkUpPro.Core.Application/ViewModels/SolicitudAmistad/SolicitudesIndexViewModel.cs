
using LinkUpPro.Core.Domain.Common.Enums;

namespace LinkUpPro.Core.Application.ViewModels.SolicitudAmistad
{
    public class SolicitudesIndexViewModel
    {
        public List<SolicitudItemViewModel> PendientesRecibidas { get; set; } = [];
        public List<SolicitudEnviadaViewModel> Enviadas { get; set; } = [];
    }

    public class SolicitudItemViewModel
    {
        public int Id { get; set; }
        public required string EmisorId { get; set; }
        public required string EmisorNombre { get; set; }
        public required string EmisorApellido { get; set; }
        public required string EmisorNombreUsuario { get; set; }
        public string? EmisorFotoPerfil { get; set; }
        public int AmigosEnComun { get; set; }
        public DateTime FechaEnvio { get; set; }
    }

    public class SolicitudEnviadaViewModel
    {
        public int Id { get; set; }
        public required string ReceptorId { get; set; }
        public required string ReceptorNombre { get; set; }
        public required string ReceptorApellido { get; set; }
        public required string ReceptorNombreUsuario { get; set; }
        public string? ReceptorFotoPerfil { get; set; }
        public int AmigosEnComun { get; set; }
        public DateTime FechaEnvio { get; set; }
        public EstadoSolicitud Estado { get; set; }
        public DateTime? FechaRespuesta { get; set; }
    }
}