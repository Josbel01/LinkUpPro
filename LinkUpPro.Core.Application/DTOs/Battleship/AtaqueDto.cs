
namespace LinkUpPro.Core.Application.DTOs.Battleship
{
    public class AtaqueDto
    {
        public int Id { get; set; }
        public int PartidaId { get; set; }
        public required string AtacanteId { get; set; }
        public int Fila { get; set; }
        public int Columna { get; set; }
        public bool Acertado { get; set; }
        public DateTime FechaAtaque { get; set; }
    }
}