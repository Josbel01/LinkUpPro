using LinkUpPro.Core.Application.Interfaces.Services;
using LinkUpPro.Core.Application.ViewModels.SolicitudAmistad;
using LinkUpPro.Core.Domain.Common.Enums;
using LinkUpPro.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LinkUpPro.Controllers
{
    [Authorize]
    public class SolicitudAmistadController : BaseController
    {
        private readonly ISolicitudAmistadService _solicitudService;
        private readonly IAmistadService _amistadService;
        private readonly IAccountService _accountService;
        private readonly INotificacionService _notificacionService;
        private readonly UserManager<AppUser> _userManager;

        public SolicitudAmistadController(
            ISolicitudAmistadService solicitudService,
            IAmistadService amistadService,
            IAccountService accountService,
            INotificacionService notificacionService,
            UserManager<AppUser> userManager)
        {
            _solicitudService = solicitudService;
            _amistadService = amistadService;
            _accountService = accountService;
            _notificacionService = notificacionService;
            _userManager = userManager;
            SetServices(notificacionService, userManager, solicitudService);
        }

        // ──────────────────────────────────────────
        // INDEX — Listados de solicitudes
        // ──────────────────────────────────────────
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToRoute(new { controller = "Login", action = "Index" });

            var pendientes = await _solicitudService.GetPendientesRecibidosAsync(user.Id);
            var enviadas = await _solicitudService.GetEnviadasAsync(user.Id);

            // Obtener datos de emisores y receptores
            var emisorIds = pendientes.Select(s => s.EmisorId).ToList();
            var receptorIds = enviadas.Select(s => s.ReceptorId).ToList();
            var allIds = emisorIds.Union(receptorIds).Distinct().ToList();
            var usuarios = await _accountService.ObtenerUsuariosPorIdsAsync(allIds);
            var usuariosDict = usuarios.ToDictionary(u => u.Id);

            var pendientesVM = new List<SolicitudItemViewModel>();
            foreach (var s in pendientes)
            {
                usuariosDict.TryGetValue(s.EmisorId, out var emisor);
                if (emisor == null || !emisor.Activo) continue;

                int enComun = await _amistadService.ContarAmigosEnComunAsync(user.Id, s.EmisorId);
                pendientesVM.Add(new SolicitudItemViewModel
                {
                    Id = s.Id,
                    EmisorId = s.EmisorId,
                    EmisorNombre = emisor.Nombre,
                    EmisorApellido = emisor.Apellido,
                    EmisorNombreUsuario = emisor.NombreUsuario,
                    EmisorFotoPerfil = emisor.FotoPerfil,
                    AmigosEnComun = enComun,
                    FechaEnvio = s.FechaEnvio
                });
            }

            var enviadasVM = new List<SolicitudEnviadaViewModel>();
            foreach (var s in enviadas)
            {
                usuariosDict.TryGetValue(s.ReceptorId, out var receptor);
                if (receptor == null || !receptor.Activo) continue;

                int enComun = await _amistadService.ContarAmigosEnComunAsync(user.Id, s.ReceptorId);
                enviadasVM.Add(new SolicitudEnviadaViewModel
                {
                    Id = s.Id,
                    ReceptorId = s.ReceptorId,
                    ReceptorNombre = receptor.Nombre,
                    ReceptorApellido = receptor.Apellido,
                    ReceptorNombreUsuario = receptor.NombreUsuario,
                    ReceptorFotoPerfil = receptor.FotoPerfil,
                    AmigosEnComun = enComun,
                    FechaEnvio = s.FechaEnvio,
                    Estado = s.Estado,
                    FechaRespuesta = s.FechaRespuesta
                });
            }

            return View(new SolicitudesIndexViewModel
            {
                PendientesRecibidas = pendientesVM,
                Enviadas = enviadasVM
            });
        }

        // ──────────────────────────────────────────
        // ACEPTAR
        // ──────────────────────────────────────────
        public async Task<IActionResult> Aceptar(int id)
        {
            var solicitud = await _solicitudService.GetPendientesRecibidosAsync(
                (await _userManager.GetUserAsync(User))!.Id);
            var item = solicitud.FirstOrDefault(s => s.Id == id);
            if (item == null)
            {
                TempData["Error"] = "Esta solicitud ya no se encuentra disponible.";
                return RedirectToRoute(new { controller = "SolicitudAmistad", action = "Index" });
            }

            var emisor = await _accountService.ObtenerPorIdAsync(item.EmisorId);
            ViewBag.NombreUsuarioEmisor = emisor?.NombreUsuario ?? "";
            ViewBag.SolicitudId = id;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AceptarConfirmado(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToRoute(new { controller = "Login", action = "Index" });

            var (exito, mensaje) = await _solicitudService.AceptarSolicitudAsync(id, user.Id);
            if (exito)
                TempData["Exito"] = mensaje;
            else
                TempData["Error"] = mensaje;

            return RedirectToRoute(new { controller = "SolicitudAmistad", action = "Index" });
        }

        // ──────────────────────────────────────────
        // RECHAZAR
        // ──────────────────────────────────────────
        public async Task<IActionResult> Rechazar(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToRoute(new { controller = "Login", action = "Index" });

            var pendientes = await _solicitudService.GetPendientesRecibidosAsync(user.Id);
            var item = pendientes.FirstOrDefault(s => s.Id == id);
            if (item == null)
            {
                TempData["Error"] = "Esta solicitud ya no se encuentra disponible.";
                return RedirectToRoute(new { controller = "SolicitudAmistad", action = "Index" });
            }

            var emisor = await _accountService.ObtenerPorIdAsync(item.EmisorId);
            ViewBag.NombreUsuarioEmisor = emisor?.NombreUsuario ?? "";
            ViewBag.SolicitudId = id;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RechazarConfirmado(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToRoute(new { controller = "Login", action = "Index" });

            var (exito, mensaje) = await _solicitudService.RechazarSolicitudAsync(id, user.Id);
            if (exito)
                TempData["Exito"] = mensaje;
            else
                TempData["Error"] = mensaje;

            return RedirectToRoute(new { controller = "SolicitudAmistad", action = "Index" });
        }

        // ──────────────────────────────────────────
        // CANCELAR
        // ──────────────────────────────────────────
        public async Task<IActionResult> Cancelar(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToRoute(new { controller = "Login", action = "Index" });

            var enviadas = await _solicitudService.GetEnviadasAsync(user.Id);
            var item = enviadas.FirstOrDefault(s => s.Id == id);
            if (item == null)
            {
                TempData["Error"] = "Esta solicitud ya no se encuentra disponible.";
                return RedirectToRoute(new { controller = "SolicitudAmistad", action = "Index" });
            }

            var receptor = await _accountService.ObtenerPorIdAsync(item.ReceptorId);
            ViewBag.NombreUsuarioReceptor = receptor?.NombreUsuario ?? "";
            ViewBag.SolicitudId = id;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelarConfirmado(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToRoute(new { controller = "Login", action = "Index" });

            var (exito, mensaje) = await _solicitudService.CancelarSolicitudAsync(id, user.Id);
            if (exito)
                TempData["Exito"] = mensaje;
            else
                TempData["Error"] = mensaje;

            return RedirectToRoute(new { controller = "SolicitudAmistad", action = "Index" });
        }

        // ──────────────────────────────────────────
        // ELIMINAR DEL HISTORIAL
        // ──────────────────────────────────────────
        public IActionResult EliminarHistorial(int id)
        {
            ViewBag.SolicitudId = id;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarHistorialConfirmado(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToRoute(new { controller = "Login", action = "Index" });

            var result = await _solicitudService.OcultarDelHistorialAsync(id, user.Id);
            if (result)
                TempData["Exito"] = "La solicitud fue eliminada de su historial.";
            else
                TempData["Error"] = "No se pudo eliminar la solicitud del historial.";

            return RedirectToRoute(new { controller = "SolicitudAmistad", action = "Index" });
        }

        // ──────────────────────────────────────────
        // NUEVA SOLICITUD
        // ──────────────────────────────────────────
        public async Task<IActionResult> Nueva(string? busqueda)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToRoute(new { controller = "Login", action = "Index" });

            var amigosIds = await _amistadService.ObtenerAmigosIdsAsync(user.Id);
            var excluidos = await _solicitudService
                .ObtenerUsuariosDisponiblesAsync(user.Id, amigosIds);

            var todosActivos = await _accountService.ObtenerTodosActivosAsync();

            var disponibles = todosActivos
                .Where(u => !excluidos.Contains(u.Id))
                .ToList();

            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                var b = busqueda.Trim().ToLower();
                disponibles = disponibles
                    .Where(u => u.NombreUsuario.ToLower().Contains(b))
                    .ToList();
            }

            var vm = new NuevaSolicitudViewModel
            {
                BusquedaNombreUsuario = busqueda
            };

            foreach (var u in disponibles)
            {
                int enComun = await _amistadService.ContarAmigosEnComunAsync(user.Id, u.Id);
                vm.UsuariosDisponibles.Add(new UsuarioDisponibleViewModel
                {
                    Id = u.Id,
                    Nombre = u.Nombre,
                    Apellido = u.Apellido,
                    NombreUsuario = u.NombreUsuario,
                    FotoPerfil = u.FotoPerfil,
                    AmigosEnComun = enComun
                });
            }

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EnviarSolicitud(string? usuarioSeleccionadoId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToRoute(new { controller = "Login", action = "Index" });

            if (string.IsNullOrWhiteSpace(usuarioSeleccionadoId))
            {
                TempData["Error"] = "Debe seleccionar un usuario para enviar la solicitud de amistad.";
                return RedirectToRoute(new { controller = "SolicitudAmistad", action = "Nueva" });
            }

            // Validaciones en servidor
            if (usuarioSeleccionadoId == user.Id)
            {
                TempData["Error"] = "No puede enviarse una solicitud a sí mismo.";
                return RedirectToRoute(new { controller = "SolicitudAmistad", action = "Nueva" });
            }

            bool sonAmigos = await _amistadService.SonAmigosAsync(user.Id, usuarioSeleccionadoId);
            if (sonAmigos)
            {
                TempData["Error"] = "Este usuario ya forma parte de su lista de amigos.";
                return RedirectToRoute(new { controller = "SolicitudAmistad", action = "Nueva" });
            }

            bool pendiente = await _solicitudService
                .ExisteSolicitudPendienteAsync(user.Id, usuarioSeleccionadoId);
            if (pendiente)
            {
                TempData["Error"] = "Ya existe una solicitud pendiente entre usted y este usuario.";
                return RedirectToRoute(new { controller = "SolicitudAmistad", action = "Nueva" });
            }

            var result = await _solicitudService.EnviarSolicitudAsync(user.Id, usuarioSeleccionadoId);
            if (result != null)
                TempData["Exito"] = "La solicitud de amistad fue enviada correctamente.";
            else
                TempData["Error"] = "No se pudo enviar la solicitud. Inténtelo nuevamente.";

            return RedirectToRoute(new { controller = "SolicitudAmistad", action = "Index" });
        }
    }
}