using LinkUpPro.Core.Domain.Common.Enums;


namespace LinkUpPro.Core.Application.DTOs.Amistad
{
    public class AmistadDto
    {
        public int Id { get; set; }
        public required string UsuarioUnoId { get; set; }
        public required string UsuarioDosId { get; set; }
        public required EstadoAmistad Estado { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
    }
}
