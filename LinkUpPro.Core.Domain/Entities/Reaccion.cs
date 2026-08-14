

using LinkUpPro.Core.Domain.Common.Enums;

namespace LinkUpPro.Core.Domain.Entities
{
    public class Reaccion
    {
        public int Id { get; set; }
        public required string UsuarioId { get; set; }
        public required int PublicacionId { get; set; }
        public required TipoReaccion TipoReaccion { get; set; }
        public DateTime FechaCreacion { get; set; }

        // Navigation properties
        public Publicacion? Publicacion { get; set; }
    }
}
