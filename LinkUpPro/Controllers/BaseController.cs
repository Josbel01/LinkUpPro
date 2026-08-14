using LinkUpPro.Core.Application.Interfaces.Services;
using LinkUpPro.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace LinkUpPro.Controllers
{
    public class BaseController : Controller
    {
        protected INotificacionService? NotificacionService { get; private set; }
        protected UserManager<AppUser>? UserManagerBase { get; private set; }

        public void SetServices(
            INotificacionService notificacionService,
            UserManager<AppUser> userManager)
        {
            NotificacionService = notificacionService;
            UserManagerBase = userManager;
        }

        public override async Task OnActionExecutionAsync(
 ActionExecutingContext context, ActionExecutionDelegate next)
        {
            try
            {
                if (NotificacionService != null && UserManagerBase != null
                    && context.HttpContext.User.Identity?.IsAuthenticated == true)
                {
                    var user = await UserManagerBase
                        .GetUserAsync(context.HttpContext.User);
                    if (user != null)
                    {
                        int noLeidas = await NotificacionService
                            .ContarNoLeidasAsync(user.Id);

                        // Usar Items en lugar de ViewBag — funciona en cualquier contexto
                        context.HttpContext.Items["NotificacionesNoLeidas"] =
                            noLeidas > 0 ? noLeidas : (int?)null;

                        if (SolicitudService != null)
                        {
                            int pendientes = await SolicitudService
                                .ContarPendientesRecibidosAsync(user.Id);
                            context.HttpContext.Items["SolicitudesPendientes"] =
                                pendientes > 0 ? pendientes : (int?)null;
                        }
                    }
                }
            }
            catch { }

            await next();
        }

        protected ISolicitudAmistadService? SolicitudService { get; private set; }

        public void SetServices(
            INotificacionService notificacionService,
            UserManager<AppUser> userManager,
            ISolicitudAmistadService? solicitudService = null)
        {
            NotificacionService = notificacionService;
            UserManagerBase = userManager;
            SolicitudService = solicitudService;
        }
    }
}