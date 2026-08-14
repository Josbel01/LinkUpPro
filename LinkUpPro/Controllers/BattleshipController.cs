using LinkUpPro.Core.Application.Interfaces.Services;
using LinkUpPro.Core.Domain.Common.Enums;
using LinkUpPro.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LinkUpPro.Controllers
{
    [Authorize]
    public class BattleshipController : BaseController
    {
        private readonly IBattleshipService _battleshipService;
        private readonly IAmistadService _amistadService;
        private readonly IAccountService _accountService;
        private readonly INotificacionService _notificacionService;
        private readonly UserManager<AppUser> _userManager;

        private static readonly int[] TamaniosBarcos = [2, 3, 3, 4, 5];

        public BattleshipController(
            IBattleshipService battleshipService,
            IAmistadService amistadService,
            IAccountService accountService,
            INotificacionService notificacionService,
            UserManager<AppUser> userManager)
        {
            _battleshipService = battleshipService;
            _amistadService = amistadService;
            _accountService = accountService;
            _notificacionService = notificacionService;
            _userManager = userManager;
            SetServices(notificacionService, userManager);
        }

        // ──────────────────────────────────────────
        // INDEX — Partidas activas + historial
        // ──────────────────────────────────────────
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToRoute(new { controller = "Login", action = "Index" });

            var activas = await _battleshipService.GetPartidasActivasAsync(user.Id);
            var historial = await _battleshipService.GetHistorialAsync(user.Id);

            // Obtener nombres de oponentes
            var oponenteIds = activas.Select(p =>
                    p.Jugador1Id == user.Id ? p.Jugador2Id : p.Jugador1Id)
                .Union(historial.Select(p =>
                    p.Jugador1Id == user.Id ? p.Jugador2Id : p.Jugador1Id))
                .Distinct().ToList();

            var usuarios = await _accountService.ObtenerUsuariosPorIdsAsync(oponenteIds);
            var usuariosDict = usuarios.ToDictionary(u => u.Id);

            ViewBag.PartidasActivas = activas;
            ViewBag.Historial = historial;
            ViewBag.UsuariosDict = usuariosDict;
            ViewBag.UserId = user.Id;

            // Estadísticas
            ViewBag.TotalPartidas = historial.Count;
            ViewBag.Ganadas = historial.Count(p => p.GanadorId == user.Id);
            ViewBag.Perdidas = historial.Count(p => p.GanadorId != user.Id);

            return View();
        }

        // ──────────────────────────────────────────
        // NUEVA PARTIDA
        // ──────────────────────────────────────────
        public async Task<IActionResult> NuevaPartida(string? busqueda)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToRoute(new { controller = "Login", action = "Index" });

            var amigosIds = await _amistadService.ObtenerAmigosIdsAsync(user.Id);
            var amigosData = await _accountService.ObtenerUsuariosPorIdsAsync(amigosIds);
            var amigosActivos = amigosData.Where(a => a.Activo).ToList();

            // Excluir amigos con partida activa
            var partidasActivas = await _battleshipService.GetPartidasActivasAsync(user.Id);
            var conPartidaActiva = partidasActivas
                .Select(p => p.Jugador1Id == user.Id ? p.Jugador2Id : p.Jugador1Id)
                .ToHashSet();

            var disponibles = amigosActivos
                .Where(a => !conPartidaActiva.Contains(a.Id))
                .ToList();

            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                var b = busqueda.Trim().ToLower();
                disponibles = disponibles
                    .Where(u => u.NombreUsuario.ToLower().Contains(b))
                    .ToList();
            }

            ViewBag.Disponibles = disponibles;
            ViewBag.Busqueda = busqueda;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearPartida(string? oponenteId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToRoute(new { controller = "Login", action = "Index" });

            if (string.IsNullOrWhiteSpace(oponenteId))
            {
                TempData["Error"] = "Debe seleccionar un usuario para iniciar la partida.";
                return RedirectToRoute(new { controller = "Battleship", action = "NuevaPartida" });
            }

            bool sonAmigos = await _amistadService.SonAmigosAsync(user.Id, oponenteId);
            if (!sonAmigos)
            {
                TempData["Error"] = "Solo puede jugar con sus amigos.";
                return RedirectToRoute(new { controller = "Battleship", action = "NuevaPartida" });
            }

            var partida = await _battleshipService.CrearPartidaAsync(user.Id, oponenteId);
            if (partida == null)
            {
                TempData["Error"] = "Ya existe una partida activa con este usuario.";
                return RedirectToRoute(new { controller = "Battleship", action = "NuevaPartida" });
            }

            return RedirectToRoute(new
            {
                controller = "Battleship",
                action = "SeleccionarBarco",
                id = partida.Id
            });
        }

        // ──────────────────────────────────────────
        // ENTRAR A PARTIDA
        // ──────────────────────────────────────────
        public async Task<IActionResult> EntrarPartida(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToRoute(new { controller = "Login", action = "Index" });

            var partida = await _battleshipService.GetPartidaByIdAsync(id);
            if (partida == null)
                return RedirectToRoute(new { controller = "Battleship", action = "Index" });

            if (partida.Jugador1Id != user.Id && partida.Jugador2Id != user.Id)
                return RedirectToRoute(new { controller = "Battleship", action = "Index" });

            // Verificar abandono
            await _battleshipService.VerificarAbandonoAsync(id);
            partida = await _battleshipService.GetPartidaByIdAsync(id);

            if (partida!.Estado == EstadoPartida.Finalizada)
                return RedirectToRoute(new { controller = "Battleship", action = "Index" });

            // Si no terminó configuración, ir a seleccionar barco
            bool miConfigCompleta = await _battleshipService.ConfiguracionCompletaAsync(id, user.Id);
            if (!miConfigCompleta)
                return RedirectToRoute(new
                {
                    controller = "Battleship",
                    action = "SeleccionarBarco",
                    id
                });

            // Si mi config está completa pero el otro no
            bool ambosCompletos = partida.ConfiguracionCompleta1 && partida.ConfiguracionCompleta2;
            if (!ambosCompletos)
                return RedirectToRoute(new
                {
                    controller = "Battleship",
                    action = "EsperandoOponente",
                    id
                });

            // Fase de ataque
            return RedirectToRoute(new { controller = "Battleship", action = "Ataque", id });
        }

        // ──────────────────────────────────────────
        // SELECCIONAR BARCO (Fase 1)
        // ──────────────────────────────────────────
        public async Task<IActionResult> SeleccionarBarco(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToRoute(new { controller = "Login", action = "Index" });

            var partida = await _battleshipService.GetPartidaByIdAsync(id);
            if (partida == null || partida.Estado == EstadoPartida.Finalizada)
                return RedirectToRoute(new { controller = "Battleship", action = "Index" });

            var barcosColocados = await _battleshipService.GetBarcosDelJugadorAsync(id, user.Id);
            var tamaniosPosicionados = barcosColocados.Select(b => b.Tamanio).ToList();
            var pendientes = new List<int>(TamaniosBarcos);
            foreach (var t in tamaniosPosicionados)
                pendientes.Remove(t);

            if (!pendientes.Any())
                return RedirectToRoute(new { controller = "Battleship", action = "EntrarPartida", id });

            ViewBag.PartidaId = id;
            ViewBag.BarcosPendientes = pendientes;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ProcesarSeleccionBarco(int partidaId, int tamanio)
        {
            if (tamanio <= 0)
            {
                TempData["Error"] = "Debe seleccionar un barco.";
                return RedirectToRoute(new
                {
                    controller = "Battleship",
                    action = "SeleccionarBarco",
                    id = partidaId
                });
            }

            return RedirectToRoute(new
            {
                controller = "Battleship",
                action = "PosicionarBarco",
                id = partidaId,
                tamanio
            });
        }

        // ──────────────────────────────────────────
        // POSICIONAR BARCO — tablero para elegir celda
        // ──────────────────────────────────────────
        public async Task<IActionResult> PosicionarBarco(int id, int tamanio)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToRoute(new { controller = "Login", action = "Index" });

            var posOcupadas = await _battleshipService.GetPosicionesOcupadasAsync(id, user.Id);

            ViewBag.PartidaId = id;
            ViewBag.Tamanio = tamanio;
            ViewBag.PosicionesOcupadas = posOcupadas;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SeleccionarCelda(int partidaId, int tamanio, int fila, int columna)
        {
            return RedirectToRoute(new
            {
                controller = "Battleship",
                action = "SeleccionarDireccion",
                id = partidaId,
                tamanio,
                fila,
                columna
            });
        }

        // ──────────────────────────────────────────
        // SELECCIONAR DIRECCIÓN
        // ──────────────────────────────────────────
        public IActionResult SeleccionarDireccion(int id, int tamanio, int fila, int columna,
            string? error = null)
        {
            ViewBag.PartidaId = id;
            ViewBag.Tamanio = tamanio;
            ViewBag.Fila = fila;
            ViewBag.Columna = columna;
            ViewBag.Error = error;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarDireccion(
            int partidaId, int tamanio, int fila, int columna, DireccionBarco direccion)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToRoute(new { controller = "Login", action = "Index" });

            var (valido, mensaje) = await _battleshipService.PosicionarBarcoAsync(
                partidaId, user.Id, tamanio, fila, columna, direccion);

            if (!valido)
            {
                return RedirectToRoute(new
                {
                    controller = "Battleship",
                    action = "SeleccionarDireccion",
                    id = partidaId,
                    tamanio,
                    fila,
                    columna,
                    error = mensaje
                });
            }

            return RedirectToRoute(new
            {
                controller = "Battleship",
                action = "SeleccionarBarco",
                id = partidaId
            });
        }

        // ──────────────────────────────────────────
        // ESPERANDO OPONENTE
        // ──────────────────────────────────────────
        public async Task<IActionResult> EsperandoOponente(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToRoute(new { controller = "Login", action = "Index" });

            var partida = await _battleshipService.GetPartidaByIdAsync(id);
            if (partida == null)
                return RedirectToRoute(new { controller = "Battleship", action = "Index" });

            if (partida.ConfiguracionCompleta1 && partida.ConfiguracionCompleta2)
                return RedirectToRoute(new { controller = "Battleship", action = "Ataque", id });

            var misBarcosPos = await _battleshipService.GetBarcosDelJugadorAsync(id, user.Id);
            ViewBag.PartidaId = id;
            ViewBag.MisBarcos = misBarcosPos;
            return View();
        }

        // ──────────────────────────────────────────
        // TABLERO DE ATAQUE
        // ──────────────────────────────────────────
        public async Task<IActionResult> Ataque(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToRoute(new { controller = "Login", action = "Index" });

            var partida = await _battleshipService.GetPartidaByIdAsync(id);
            if (partida == null)
                return RedirectToRoute(new { controller = "Battleship", action = "Index" });

            if (partida.Jugador1Id != user.Id && partida.Jugador2Id != user.Id)
                return RedirectToRoute(new { controller = "Battleship", action = "Index" });

            // Verificar abandono
            await _battleshipService.VerificarAbandonoAsync(id);
            partida = await _battleshipService.GetPartidaByIdAsync(id);

            if (partida!.Estado == EstadoPartida.Finalizada)
                return RedirectToRoute(new { controller = "Battleship", action = "Index" });

            bool esMiTurno = await _battleshipService.EsTurnoDelJugadorAsync(id, user.Id);
            var misAtaques = await _battleshipService.GetAtaquesDelJugadorAsync(id, user.Id);

            string oponenteId = partida.Jugador1Id == user.Id
                ? partida.Jugador2Id : partida.Jugador1Id;
            var oponente = await _accountService.ObtenerPorIdAsync(oponenteId);

            ViewBag.PartidaId = id;
            ViewBag.EsMiTurno = esMiTurno;
            ViewBag.MisAtaques = misAtaques;
            ViewBag.OponenteNombreUsuario = oponente?.NombreUsuario ?? "";
            ViewBag.Partida = partida;
            ViewBag.UserId = user.Id;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RealizarAtaque(int partidaId, int fila, int columna)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToRoute(new { controller = "Login", action = "Index" });

            var (valido, mensaje, acertado, finPartida) = await _battleshipService
                .AtacarAsync(partidaId, user.Id, fila, columna);

            if (finPartida)
            {
                TempData["Exito"] = "¡Ganaste! Hundiste todos los barcos del oponente.";
                return RedirectToRoute(new { controller = "Battleship", action = "Index" });
            }

            if (!valido && mensaje != "Esta celda ya fue atacada.")
                TempData["Error"] = mensaje;

            return RedirectToRoute(new { controller = "Battleship", action = "Ataque", id = partidaId });
        }

        // ──────────────────────────────────────────
        // VER MI TABLERO
        // ──────────────────────────────────────────
        public async Task<IActionResult> VerMiTablero(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToRoute(new { controller = "Login", action = "Index" });

            var partida = await _battleshipService.GetPartidaByIdAsync(id);
            if (partida == null)
                return RedirectToRoute(new { controller = "Battleship", action = "Index" });

            if (partida.Jugador1Id != user.Id && partida.Jugador2Id != user.Id)
                return RedirectToRoute(new { controller = "Battleship", action = "Index" });

            string oponenteId = partida.Jugador1Id == user.Id
                ? partida.Jugador2Id : partida.Jugador1Id;

            var misBarcos = await _battleshipService.GetBarcosDelJugadorAsync(id, user.Id);
            var ataquesOponente = await _battleshipService.GetAtaquesDelJugadorAsync(id, oponenteId);

            ViewBag.PartidaId = id;
            ViewBag.MisBarcos = misBarcos;
            ViewBag.AtaquesRecibidos = ataquesOponente;
            return View();
        }

        // ──────────────────────────────────────────
        // RENDIRSE
        // ──────────────────────────────────────────
        public async Task<IActionResult> Rendirse(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToRoute(new { controller = "Login", action = "Index" });

            var partida = await _battleshipService.GetPartidaByIdAsync(id);
            if (partida == null || partida.Estado == EstadoPartida.Finalizada)
                return RedirectToRoute(new { controller = "Battleship", action = "Index" });

            ViewBag.PartidaId = id;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RendirseConfirmado(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToRoute(new { controller = "Login", action = "Index" });

            var result = await _battleshipService.RendirseAsync(id, user.Id);
            if (result)
                TempData["Error"] = "Te rendiste. El oponente gana la partida.";

            return RedirectToRoute(new { controller = "Battleship", action = "Index" });
        }

        // ──────────────────────────────────────────
        // RESULTADO (HISTORIAL)
        // ──────────────────────────────────────────
        public async Task<IActionResult> Resultado(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToRoute(new { controller = "Login", action = "Index" });

            var partida = await _battleshipService.GetPartidaByIdAsync(id);
            if (partida == null || partida.Estado != EstadoPartida.Finalizada)
                return RedirectToRoute(new { controller = "Battleship", action = "Index" });

            if (partida.Jugador1Id != user.Id && partida.Jugador2Id != user.Id)
                return RedirectToRoute(new { controller = "Battleship", action = "Index" });

            string oponenteId = partida.Jugador1Id == user.Id
                ? partida.Jugador2Id : partida.Jugador1Id;

            var misAtaques = await _battleshipService.GetAtaquesDelJugadorAsync(id, user.Id);
            var misBarcos = await _battleshipService.GetBarcosDelJugadorAsync(id, user.Id);
            var oponente = await _accountService.ObtenerPorIdAsync(oponenteId);

            ViewBag.PartidaId = id;
            ViewBag.MisAtaques = misAtaques;
            ViewBag.MisBarcos = misBarcos;
            ViewBag.Partida = partida;
            ViewBag.UserId = user.Id;
            ViewBag.OponenteId = oponenteId;
            ViewBag.OponenteNombreUsuario = oponente?.NombreUsuario ?? "";
            ViewBag.Gane = partida.GanadorId == user.Id;

            return View();
        }

        public async Task<IActionResult> VerTableroOponente(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToRoute(new { controller = "Login", action = "Index" });

            var partida = await _battleshipService.GetPartidaByIdAsync(id);
            if (partida == null || partida.Estado != EstadoPartida.Finalizada)
                return RedirectToRoute(new { controller = "Battleship", action = "Index" });

            if (partida.Jugador1Id != user.Id && partida.Jugador2Id != user.Id)
                return RedirectToRoute(new { controller = "Battleship", action = "Index" });

            string oponenteId = partida.Jugador1Id == user.Id
                ? partida.Jugador2Id : partida.Jugador1Id;

            var ataquesOponente = await _battleshipService
                .GetAtaquesDelJugadorAsync(id, oponenteId);
            var barcosOponente = await _battleshipService
                .GetBarcosDelJugadorAsync(id, oponenteId);

            ViewBag.PartidaId = id;
            ViewBag.AtaquesOponente = ataquesOponente;
            ViewBag.BarcosOponente = barcosOponente;

            return View();
        }
    }
}