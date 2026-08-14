using LinkUpPro.Core.Application.DTOs.Battleship;
using LinkUpPro.Core.Application.Interfaces.Services;
using LinkUpPro.Core.Domain.Common.Enums;
using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LinkUpPro.Core.Application.Services
{
    public class BattleshipService : IBattleshipService
    {
        private readonly IPartidaRepository _partidaRepository;
        private readonly IBarcoRepository _barcoRepository;
        private readonly IPosicionBarcoRepository _posicionRepository;
        private readonly IAtaqueRepository _ataqueRepository;

        // Tamaños de barcos por defecto
        private static readonly int[] TamaniosBarcos = [2, 3, 3, 4, 5];

        public BattleshipService(
            IPartidaRepository partidaRepository,
            IBarcoRepository barcoRepository,
            IPosicionBarcoRepository posicionRepository,
            IAtaqueRepository ataqueRepository)
        {
            _partidaRepository = partidaRepository;
            _barcoRepository = barcoRepository;
            _posicionRepository = posicionRepository;
            _ataqueRepository = ataqueRepository;
        }

        // ──────────────────────────────────────────
        // PARTIDAS
        // ──────────────────────────────────────────

        public async Task<PartidaDto?> CrearPartidaAsync(string jugador1Id, string jugador2Id)
        {
            // Verificar que no existe partida activa entre ellos
            var existente = await _partidaRepository.GetAllQuery()
                .AnyAsync(p =>
                    p.Estado != EstadoPartida.Finalizada &&
                    ((p.Jugador1Id == jugador1Id && p.Jugador2Id == jugador2Id) ||
                     (p.Jugador1Id == jugador2Id && p.Jugador2Id == jugador1Id)));

            if (existente) return null;

            var partida = new Partida
            {
                Jugador1Id = jugador1Id,
                Jugador2Id = jugador2Id,
                Estado = EstadoPartida.Configuracion,
                TurnoActualUserId = jugador1Id,
                FechaInicio = DateTime.UtcNow,
                ConfiguracionCompleta1 = false,
                ConfiguracionCompleta2 = false
            };

            var result = await _partidaRepository.AddAsync(partida);
            return result == null ? null : MapPartidaToDto(result);
        }

        public async Task<List<PartidaDto>> GetPartidasActivasAsync(string usuarioId)
        {
            var list = await _partidaRepository.GetAllQuery()
                .Where(p => p.Estado != EstadoPartida.Finalizada &&
                            (p.Jugador1Id == usuarioId || p.Jugador2Id == usuarioId))
                .OrderByDescending(p => p.FechaInicio)
                .ToListAsync();

            return list.Select(MapPartidaToDto).ToList();
        }

        public async Task<List<PartidaDto>> GetHistorialAsync(string usuarioId)
        {
            var list = await _partidaRepository.GetAllQuery()
                .Where(p => p.Estado == EstadoPartida.Finalizada &&
                            (p.Jugador1Id == usuarioId || p.Jugador2Id == usuarioId))
                .OrderByDescending(p => p.FechaFin)
                .ToListAsync();

            return list.Select(MapPartidaToDto).ToList();
        }

        public async Task<PartidaDto?> GetPartidaByIdAsync(int partidaId)
        {
            var p = await _partidaRepository.GetById(partidaId);
            return p == null ? null : MapPartidaToDto(p);
        }

        public async Task<bool> RendirseAsync(int partidaId, string usuarioId)
        {
            var partida = await _partidaRepository.GetById(partidaId);
            if (partida == null) return false;
            if (partida.Jugador1Id != usuarioId && partida.Jugador2Id != usuarioId)
                return false;
            if (partida.Estado == EstadoPartida.Finalizada) return false;

            string ganadorId = partida.Jugador1Id == usuarioId
                ? partida.Jugador2Id
                : partida.Jugador1Id;

            partida.Estado = EstadoPartida.Finalizada;
            partida.GanadorId = ganadorId;
            partida.FechaFin = DateTime.UtcNow;

            await _partidaRepository.UpdateAsync(partidaId, partida);
            return true;
        }

        public async Task VerificarAbandonoAsync(int partidaId)
        {
            var partida = await _partidaRepository.GetById(partidaId);
            if (partida == null || partida.Estado == EstadoPartida.Finalizada) return;
            if (partida.Estado != EstadoPartida.EnCurso) return;
            if (!partida.FechaUltimoAtaque.HasValue) return;

            // 48 horas sin atacar = abandono
            if (DateTime.UtcNow - partida.FechaUltimoAtaque.Value > TimeSpan.FromHours(48))
            {
                string ganadorId = partida.TurnoActualUserId == partida.Jugador1Id
                    ? partida.Jugador2Id
                    : partida.Jugador1Id;

                partida.Estado = EstadoPartida.Finalizada;
                partida.GanadorId = ganadorId;
                partida.FechaFin = DateTime.UtcNow;

                await _partidaRepository.UpdateAsync(partidaId, partida);
            }
        }

        // ──────────────────────────────────────────
        // BARCOS
        // ──────────────────────────────────────────

        public async Task<List<BarcoDto>> GetBarcosDelJugadorAsync(
            int partidaId, string usuarioId)
        {
            var barcos = await _barcoRepository.GetAllQuery()
                .Include(b => b.Posiciones)
                .Where(b => b.PartidaId == partidaId && b.PropietarioId == usuarioId)
                .ToListAsync();

            return barcos.Select(b => new BarcoDto
            {
                Id = b.Id,
                PartidaId = b.PartidaId,
                PropietarioId = b.PropietarioId,
                Tamanio = b.Tamanio,
                FilaInicio = b.FilaInicio,
                ColumnaInicio = b.ColumnaInicio,
                Direccion = b.Direccion,
                Hundido = b.Hundido,
                Posiciones = b.Posiciones?.Select(p => new PosicionBarcoDto
                {
                    Id = p.Id,
                    BarcoId = p.BarcoId,
                    Fila = p.Fila,
                    Columna = p.Columna,
                    Golpeada = p.Golpeada
                }).ToList() ?? []
            }).ToList();
        }

        public async Task<List<int[]>> GetPosicionesOcupadasAsync(
            int partidaId, string usuarioId)
        {
            var barcos = await _barcoRepository.GetAllQuery()
                .Include(b => b.Posiciones)
                .Where(b => b.PartidaId == partidaId && b.PropietarioId == usuarioId)
                .ToListAsync();

            var posiciones = new List<int[]>();
            foreach (var b in barcos)
                if (b.Posiciones != null)
                    foreach (var p in b.Posiciones)
                        posiciones.Add([p.Fila, p.Columna]);

            return posiciones;
        }

        public async Task<(bool valido, string mensaje)> PosicionarBarcoAsync(    int partidaId, string usuarioId, int tamanio,   int fila, int columna, DireccionBarco direccion)
        {
            var partida = await _partidaRepository.GetById(partidaId);
            if (partida == null || partida.Estado == EstadoPartida.Finalizada)
                return (false, "La partida no está disponible.");

            if (partida.Jugador1Id != usuarioId && partida.Jugador2Id != usuarioId)
                return (false, "No pertenece a esta partida.");

            // Revalidar inmediatamente antes de guardar (defensa contra doble clic)
            var barcosActuales = await _barcoRepository.GetAllQuery()
                .Where(b => b.PartidaId == partidaId && b.PropietarioId == usuarioId)
                .ToListAsync();

            var tamaniosPosicionados = barcosActuales.Select(b => b.Tamanio).ToList();
            var tamaniosPendientes = new List<int>(TamaniosBarcos);
            foreach (var t in tamaniosPosicionados)
                tamaniosPendientes.Remove(t);

            if (!tamaniosPendientes.Contains(tamanio))
                return (false, "Este barco ya fue posicionado.");

            var nuevasPosiciones = CalcularPosiciones(fila, columna, tamanio, direccion);

            if (nuevasPosiciones.Any(p => p[0] < 0 || p[0] > 11 || p[1] < 0 || p[1] > 11))
                return (false, "Debe cambiar la celda o la dirección seleccionada para poder continuar.");

            // Revalidar colisión con datos frescos de BD (no caché)
            var posOcupadasFrescas = await _posicionRepository.GetAllQuery()
                .Include(p => p.Barco)
                .Where(p => p.Barco!.PartidaId == partidaId && p.Barco.PropietarioId == usuarioId)
                .Select(p => new { p.Fila, p.Columna })
                .ToListAsync();

            bool hayColision = nuevasPosiciones.Any(np =>
                posOcupadasFrescas.Any(po => po.Fila == np[0] && po.Columna == np[1]));

            if (hayColision)
                return (false, "Debe cambiar la celda seleccionada o la dirección, ya que con la combinación actual el barco quedaría posicionado encima de otro barco.");

            try
            {
                var barco = new Barco
                {
                    PartidaId = partidaId,
                    PropietarioId = usuarioId,
                    Tamanio = tamanio,
                    FilaInicio = fila,
                    ColumnaInicio = columna,
                    Direccion = direccion,
                    Hundido = false
                };

                var barcoGuardado = await _barcoRepository.AddAsync(barco);
                if (barcoGuardado == null)
                    return (false, "Error al guardar el barco.");

                foreach (var pos in nuevasPosiciones)
                {
                    await _posicionRepository.AddAsync(new PosicionBarco
                    {
                        BarcoId = barcoGuardado.Id,
                        Fila = pos[0],
                        Columna = pos[1],
                        Golpeada = false
                    });
                }

                var totalPosicionados = barcosActuales.Count + 1;
                if (totalPosicionados == TamaniosBarcos.Length)
                {
                    bool esJugador1 = partida.Jugador1Id == usuarioId;
                    if (esJugador1)
                        partida.ConfiguracionCompleta1 = true;
                    else
                        partida.ConfiguracionCompleta2 = true;

                    if (partida.ConfiguracionCompleta1 && partida.ConfiguracionCompleta2)
                    {
                        partida.Estado = EstadoPartida.EnCurso;
                        partida.FechaUltimoAtaque = DateTime.UtcNow;
                    }

                    await _partidaRepository.UpdateAsync(partidaId, partida);
                }

                return (true, "Barco posicionado correctamente.");
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException)
            {
                return (false, "Ocurrió un error al procesar la solicitud. Inténtelo nuevamente.");
            }
        }

        // ──────────────────────────────────────────
        // ATAQUES
        // ──────────────────────────────────────────

        public async Task<(bool valido, string mensaje, bool acertado, bool finPartida)>
    AtacarAsync(int partidaId, string atacanteId, int fila, int columna)
        {
            var partida = await _partidaRepository.GetById(partidaId);
            if (partida == null || partida.Estado != EstadoPartida.EnCurso)
                return (false, "La partida no está en curso.", false, false);

            if (partida.Jugador1Id != atacanteId && partida.Jugador2Id != atacanteId)
                return (false, "No pertenece a esta partida.", false, false);

            if (partida.TurnoActualUserId != atacanteId)
                return (false, "No es su turno de atacar.", false, false);

            await VerificarAbandonoAsync(partidaId);
            partida = await _partidaRepository.GetById(partidaId);
            if (partida == null || partida.Estado == EstadoPartida.Finalizada)
                return (false, "La partida finalizó por abandono.", false, true);

            // Revalidación inmediata del turno (defensa contra doble submit)
            if (partida.TurnoActualUserId != atacanteId)
                return (false, "No es su turno de atacar.", false, false);

            bool yaAtacada = await _ataqueRepository.GetAllQuery()
                .AnyAsync(a => a.PartidaId == partidaId &&
                               a.AtacanteId == atacanteId &&
                               a.Fila == fila && a.Columna == columna);

            if (yaAtacada)
                return (false, "Esta celda ya fue atacada.", false, false);

            string oponenteId = partida.Jugador1Id == atacanteId
                ? partida.Jugador2Id
                : partida.Jugador1Id;

            var posicion = await _posicionRepository.GetAllQuery()
                .Include(p => p.Barco)
                .FirstOrDefaultAsync(p =>
                    p.Barco!.PartidaId == partidaId &&
                    p.Barco.PropietarioId == oponenteId &&
                    p.Fila == fila && p.Columna == columna);

            bool acertado = posicion != null;

            if (acertado && posicion != null)
            {
                posicion.Golpeada = true;
                await _posicionRepository.UpdateAsync(posicion.Id, posicion);

                var barco = await _barcoRepository.GetAllQuery()
                    .Include(b => b.Posiciones)
                    .FirstOrDefaultAsync(b => b.Id == posicion.BarcoId);

                if (barco?.Posiciones != null && barco.Posiciones.All(p => p.Golpeada))
                {
                    barco.Hundido = true;
                    await _barcoRepository.UpdateAsync(barco.Id, barco);
                }
            }

            try
            {
                await _ataqueRepository.AddAsync(new Ataque
                {
                    PartidaId = partidaId,
                    AtacanteId = atacanteId,
                    Fila = fila,
                    Columna = columna,
                    Acertado = acertado,
                    FechaAtaque = DateTime.UtcNow
                });
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException)
            {
                // Ataque duplicado simultáneo bloqueado
                return (false, "Esta celda ya fue atacada.", false, false);
            }

            bool finPartida = false;
            bool todosHundidos = await _barcoRepository.GetAllQuery()
                .Where(b => b.PartidaId == partidaId && b.PropietarioId == oponenteId)
                .AllAsync(b => b.Hundido);

            if (todosHundidos)
            {
                partida.Estado = EstadoPartida.Finalizada;
                partida.GanadorId = atacanteId;
                partida.FechaFin = DateTime.UtcNow;
                finPartida = true;
            }
            else
            {
                // Solo cambiar turno si sigue siendo el turno correcto (defensa final)
                var partidaActual = await _partidaRepository.GetById(partidaId);
                if (partidaActual != null && partidaActual.TurnoActualUserId == atacanteId)
                {
                    partida.TurnoActualUserId = oponenteId;
                    partida.FechaUltimoAtaque = DateTime.UtcNow;
                }
                else
                {
                    // El turno ya cambió por otra operación concurrente — no sobreescribir
                    return (true, acertado ? "¡Acierto!" : "Agua.", acertado, false);
                }
            }

            await _partidaRepository.UpdateAsync(partidaId, partida);

            return (true, acertado ? "¡Acierto!" : "Agua.", acertado, finPartida);
        }

        public async Task<List<AtaqueDto>> GetAtaquesDelJugadorAsync(
            int partidaId, string atacanteId)
        {
            var list = await _ataqueRepository.GetAllQuery()
                .Where(a => a.PartidaId == partidaId && a.AtacanteId == atacanteId)
                .ToListAsync();

            return list.Select(a => new AtaqueDto
            {
                Id = a.Id,
                PartidaId = a.PartidaId,
                AtacanteId = a.AtacanteId,
                Fila = a.Fila,
                Columna = a.Columna,
                Acertado = a.Acertado,
                FechaAtaque = a.FechaAtaque
            }).ToList();
        }

        public async Task<bool> EsTurnoDelJugadorAsync(int partidaId, string usuarioId)
        {
            var partida = await _partidaRepository.GetById(partidaId);
            if (partida == null) return false;
            return partida.TurnoActualUserId == usuarioId &&
                   partida.Estado == EstadoPartida.EnCurso;
        }

        // ──────────────────────────────────────────
        // HELPERS PRIVADOS
        // ──────────────────────────────────────────

        private static List<int[]> CalcularPosiciones(
            int fila, int columna, int tamanio, DireccionBarco direccion)
        {
            var posiciones = new List<int[]>();
            for (int i = 0; i < tamanio; i++)
            {
                posiciones.Add(direccion switch
                {
                    DireccionBarco.Derecha => [fila, columna + i],
                    DireccionBarco.Izquierda => [fila, columna - i],
                    DireccionBarco.Abajo => [fila + i, columna],
                    DireccionBarco.Arriba => [fila - i, columna],
                    _ => [fila, columna + i]
                });
            }
            return posiciones;
        }

        private static PartidaDto MapPartidaToDto(Partida p) => new()
        {
            Id = p.Id,
            Jugador1Id = p.Jugador1Id,
            Jugador2Id = p.Jugador2Id,
            Estado = p.Estado,
            TurnoActualUserId = p.TurnoActualUserId,
            GanadorId = p.GanadorId,
            FechaInicio = p.FechaInicio,
            FechaFin = p.FechaFin,
            FechaUltimoAtaque = p.FechaUltimoAtaque,
            ConfiguracionCompleta1 = p.ConfiguracionCompleta1,
            ConfiguracionCompleta2 = p.ConfiguracionCompleta2
        };

        public async Task<bool> ConfiguracionCompletaAsync(int partidaId, string usuarioId)
        {
            var partida = await _partidaRepository.GetById(partidaId);
            if (partida == null) return false;

            if (partida.Jugador1Id == usuarioId) return partida.ConfiguracionCompleta1;
            if (partida.Jugador2Id == usuarioId) return partida.ConfiguracionCompleta2;
            return false;
        }
    }
}