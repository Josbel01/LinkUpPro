

namespace LinkUpPro.Core.Domain.Entities
{
    public class PosicionBarco
    {
        public int Id { get; set; }
        public required int BarcoId { get; set; }
        public required int Fila { get; set; }
        public required int Columna { get; set; }
        public bool Golpeada { get; set; }

        // Navigation properties
        public Barco? Barco { get; set; }
    }
}
