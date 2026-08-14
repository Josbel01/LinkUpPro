using LinkUpPro.Core.Domain.Common.Enums;


namespace LinkUpPro.Core.Application.DTOs.Battleship
{
    public class PartidaDto
    {
        public int Id { get; set; }
        public required string Jugador1Id { get; set; }
        public required string Jugador2Id { get; set; }
        public required EstadoPartida Estado { get; set; }
        public string? TurnoActualUserId { get; set; }
        public string? GanadorId { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public DateTime? FechaUltimoAtaque { get; set; }
        public bool ConfiguracionCompleta1 { get; set; }
        public bool ConfiguracionCompleta2 { get; set; }
    }
}