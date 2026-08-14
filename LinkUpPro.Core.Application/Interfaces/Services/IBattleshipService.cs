using LinkUpPro.Core.Application.DTOs.Battleship;
using LinkUpPro.Core.Domain.Common.Enums;

namespace LinkUpPro.Core.Application.Interfaces.Services
{
    public interface IBattleshipService
    {
        // Partidas
        Task<PartidaDto?> CrearPartidaAsync(string jugador1Id, string jugador2Id);
        Task<List<PartidaDto>> GetPartidasActivasAsync(string usuarioId);
        Task<List<PartidaDto>> GetHistorialAsync(string usuarioId);
        Task<PartidaDto?> GetPartidaByIdAsync(int partidaId);
        Task<bool> RendirseAsync(int partidaId, string usuarioId);
        Task VerificarAbandonoAsync(int partidaId);

        // Barcos
        Task<List<BarcoDto>> GetBarcosDelJugadorAsync(int partidaId, string usuarioId);
        Task<List<int[]>> GetPosicionesOcupadasAsync(int partidaId, string usuarioId);
        Task<(bool valido, string mensaje)> PosicionarBarcoAsync(
            int partidaId, string usuarioId, int tamanio,
            int fila, int columna, DireccionBarco direccion);
        Task<bool> ConfiguracionCompletaAsync(int partidaId, string usuarioId);

        // Ataques
        Task<(bool valido, string mensaje, bool acertado, bool finPartida)> AtacarAsync(
            int partidaId, string atacanteId, int fila, int columna);
        Task<List<AtaqueDto>> GetAtaquesDelJugadorAsync(int partidaId, string atacanteId);
        Task<bool> EsTurnoDelJugadorAsync(int partidaId, string usuarioId);
    }
}