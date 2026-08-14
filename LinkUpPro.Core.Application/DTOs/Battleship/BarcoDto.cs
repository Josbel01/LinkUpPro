using LinkUpPro.Core.Domain.Common.Enums;


namespace LinkUpPro.Core.Application.DTOs.Battleship
{
    public class BarcoDto
    {
        public int Id { get; set; }
        public int PartidaId { get; set; }
        public required string PropietarioId { get; set; }
        public int Tamanio { get; set; }
        public int FilaInicio { get; set; }
        public int ColumnaInicio { get; set; }
        public DireccionBarco Direccion { get; set; }
        public bool Hundido { get; set; }
        public List<PosicionBarcoDto> Posiciones { get; set; } = [];
    }
}