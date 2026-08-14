using LinkUpPro.Core.Domain.Common.Enums;


namespace LinkUpPro.Core.Application.DTOs.Reaccion
{
    public class ReaccionDto
    {
        public int Id { get; set; }
        public required string UsuarioId { get; set; }
        public required int PublicacionId { get; set; }
        public required TipoReaccion TipoReaccion { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}
