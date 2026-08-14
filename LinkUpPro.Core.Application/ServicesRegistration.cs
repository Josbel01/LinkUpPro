using LinkUpPro.Core.Application.Interfaces.Services;
using LinkUpPro.Core.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace LinkUpPro.Core.Application
{
    public static class ServicesRegistration
    {
        public static void AddApplicationLayerIoc(this IServiceCollection services)
        {
           
            #region AutoMapper
            services.AddAutoMapper(cfg => { }, typeof(ServicesRegistration).Assembly);
            #endregion

            #region Services IOC
            services.AddScoped<IPublicacionService, PublicacionService>();
            services.AddScoped<IComentarioService, ComentarioService>();
            services.AddScoped<IReaccionService, ReaccionService>();
            services.AddScoped<INotificacionService, NotificacionService>();
            services.AddScoped<IAmistadService, AmistadService>();
            services.AddScoped<ISolicitudAmistadService, SolicitudAmistadService>();
            services.AddScoped<IBattleshipService, BattleshipService>();
            #endregion
        }
    }
}

