using LinkUpPro.Core.Application.Interfaces.Services;
using LinkUpPro.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LinkUpPro.Controllers
{
    [Authorize]
    public class NotificacionController : BaseController
    {
        private readonly INotificacionService _notificacionService;
        private readonly IPublicacionService _publicacionService;
        private readonly UserManager<AppUser> _userManager;

        // NotificacionController
        public NotificacionController(
     INotificacionService notificacionService,
     IPublicacionService publicacionService,
     UserManager<AppUser> userManager)
        {
            _notificacionService = notificacionService;
            _publicacionService = publicacionService;
            _userManager = userManager;
            SetServices(notificacionService, userManager);
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToRoute(new { controller = "Login", action = "Index" });

            var notificaciones = await _notificacionService.GetByDestinatarioAsync(user.Id);
            return View(notificaciones);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarcarLeida(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToRoute(new { controller = "Login", action = "Index" });

            await _notificacionService.MarcarComoLeidaAsync(id, user.Id);
            return RedirectToRoute(new { controller = "Notificacion", action = "Index" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarcarTodasLeidas()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToRoute(new { controller = "Login", action = "Index" });

            await _notificacionService.MarcarTodasComoLeidasAsync(user.Id);
            return RedirectToRoute(new { controller = "Notificacion", action = "Index" });
        }
    }
}