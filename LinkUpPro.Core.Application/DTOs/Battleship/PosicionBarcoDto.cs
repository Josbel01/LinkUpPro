
namespace LinkUpPro.Core.Application.DTOs.Battleship
{
    public class PosicionBarcoDto
    {
        public int Id { get; set; }
        public int BarcoId { get; set; }
        public int Fila { get; set; }
        public int Columna { get; set; }
        public bool Golpeada { get; set; }
    }
}