

using LinkUpPro.Core.Domain.Common.Enums;

namespace LinkUpPro.Core.Domain.Entities
{
    public class SolicitudAmistad
    {
        public int Id { get; set; }
        public required string EmisorId { get; set; }
        public required string ReceptorId { get; set; }
        public required EstadoSolicitud Estado { get; set; }
        public DateTime FechaEnvio { get; set; }
        public DateTime? FechaRespuesta { get; set; }
        public DateTime? FechaCancelacion { get; set; }
        public bool OcultaParaEmisor { get; set; }
    }
}
