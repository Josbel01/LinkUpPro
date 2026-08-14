using LinkUpPro.Core.Domain.Common.Enums;


namespace LinkUpPro.Core.Domain.Entities
{
    public class Partida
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

        // Navigation properties
        public ICollection<Barco>? Barcos { get; set; }
        public ICollection<Ataque>? Ataques { get; set; }
    }
}
