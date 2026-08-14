

using LinkUpPro.Core.Domain.Common.Enums;

namespace LinkUpPro.Core.Domain.Entities
{
    public class Barco
    {
        public int Id { get; set; }
        public required int PartidaId { get; set; }
        public required string PropietarioId { get; set; }
        public required int Tamanio { get; set; }
        public required int FilaInicio { get; set; }
        public required int ColumnaInicio { get; set; }
        public required DireccionBarco Direccion { get; set; }
        public bool Hundido { get; set; }

        // Navigation properties
        public Partida? Partida { get; set; }
        public ICollection<PosicionBarco>? Posiciones { get; set; }
    }
}
