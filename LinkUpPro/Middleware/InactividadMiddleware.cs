using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;


namespace LinkUpPro.Middleware
{
    public class InactividadMiddleware
    {
        private readonly RequestDelegate _next;
        private const int MinutosInactividad = 30;

        public InactividadMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.User.Identity?.IsAuthenticated == true)
            {
                // Verificar si tiene sesión persistente (mantener sesión)
                var mantener = context.Session.GetString("MantenerSesion");

                if (mantener != "true")
                {
                    // Sesión sin mantener — verificar inactividad de 30 minutos
                    var lastActivity = context.Session.GetString("UltimaActividad");
                    var ahora = DateTime.UtcNow;

                    if (!string.IsNullOrEmpty(lastActivity))
                    {
                        if (DateTime.TryParse(lastActivity, out var ultima))
                        {
                            if ((ahora - ultima).TotalMinutes > MinutosInactividad)
                            {
                                await context.SignOutAsync(
                                    IdentityConstants.ApplicationScheme);
                                context.Session.Clear();

                                // Solo redirigir si no es una petición de API/ajax
                                if (!context.Request.Headers["X-Requested-With"]
                                    .ToString().Contains("XMLHttpRequest"))
                                {
                                    context.Response.Redirect("/Login?inactividad=true");
                                    return;
                                }
                            }
                        }
                    }

                    // Renovar tiempo de actividad
                    context.Session.SetString("UltimaActividad", ahora.ToString("O"));
                }
                // Si mantenerSesion == "true", la cookie persiste 7 días por Identity
                // y no se verifica inactividad
            }

            await _next(context);
        }
    }
}