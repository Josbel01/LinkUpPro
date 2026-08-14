

namespace LinkUpPro.Core.Domain.Entities
{
    public class Ataque
    {
        public int Id { get; set; }
        public required int PartidaId { get; set; }
        public required string AtacanteId { get; set; }
        public required int Fila { get; set; }
        public required int Columna { get; set; }
        public bool Acertado { get; set; }
        public DateTime FechaAtaque { get; set; }

        // Navigation properties
        public Partida? Partida { get; set; }
    }
}
