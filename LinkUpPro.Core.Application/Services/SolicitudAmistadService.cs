using LinkUpPro.Core.Application.DTOs.SolicitudAmistad;
using LinkUpPro.Core.Application.Interfaces.Services;
using LinkUpPro.Core.Domain.Common.Enums;
using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LinkUpPro.Core.Application.Services
{
    public class SolicitudAmistadService : ISolicitudAmistadService
    {
        private readonly ISolicitudAmistadRepository _solicitudRepository;
        private readonly IAmistadService _amistadService;

        public SolicitudAmistadService(
            ISolicitudAmistadRepository solicitudRepository,
            IAmistadService amistadService)
        {
            _solicitudRepository = solicitudRepository;
            _amistadService = amistadService;
        }

        public async Task<SolicitudAmistadDto?> EnviarSolicitudAsync(string emisorId, string receptorId)
        {
            // Validaciones
            if (emisorId == receptorId) return null;
            if (await _amistadService.SonAmigosAsync(emisorId, receptorId)) return null;
            if (await ExisteSolicitudPendienteAsync(emisorId, receptorId)) return null;

            var solicitud = new SolicitudAmistad
            {
                EmisorId = emisorId,
                ReceptorId = receptorId,
                Estado = EstadoSolicitud.EnEspera,
                FechaEnvio = DateTime.UtcNow,
                OcultaParaEmisor = false
            };

            try
            {
                var result = await _solicitudRepository.AddAsync(solicitud);
                if (result == null) return null;
                return MapToDto(result);
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException)
            {
                // Concurrencia: otra solicitud se creó justo antes — no duplicar
                return null;
            }
        }

        public async Task<(bool exito, string mensaje)> AceptarSolicitudAsync(
            int solicitudId, string receptorId)
        {
            var solicitud = await _solicitudRepository.GetById(solicitudId);
            if (solicitud == null)
                return (false, "Esta solicitud ya no se encuentra disponible para ser aceptada.");

            if (solicitud.ReceptorId != receptorId)
                return (false, "No posee permisos para realizar esta acción sobre la solicitud.");

            if (solicitud.Estado != EstadoSolicitud.EnEspera)
                return (false, "Esta solicitud ya no se encuentra disponible para ser aceptada.");

            // Verificar si ya son amigos
            if (await _amistadService.SonAmigosAsync(solicitud.EmisorId, solicitud.ReceptorId))
                return (false, "Este usuario ya forma parte de su lista de amigos.");

            // Operación atómica: cambiar estado + crear/reactivar amistad
            solicitud.Estado = EstadoSolicitud.Aceptada;
            solicitud.FechaRespuesta = DateTime.UtcNow;
            await _solicitudRepository.UpdateAsync(solicitudId, solicitud);

            await _amistadService.CrearOReactivarAsync(solicitud.EmisorId, solicitud.ReceptorId);

            return (true, "La solicitud fue aceptada correctamente.");
        }

        public async Task<(bool exito, string mensaje)> RechazarSolicitudAsync(
            int solicitudId, string receptorId)
        {
            var solicitud = await _solicitudRepository.GetById(solicitudId);
            if (solicitud == null)
                return (false, "Esta solicitud ya no se encuentra disponible.");

            if (solicitud.ReceptorId != receptorId)
                return (false, "No posee permisos para realizar esta acción sobre la solicitud.");

            if (solicitud.Estado != EstadoSolicitud.EnEspera)
                return (false, "Esta solicitud ya fue respondida o cancelada.");

            solicitud.Estado = EstadoSolicitud.Rechazada;
            solicitud.FechaRespuesta = DateTime.UtcNow;
            await _solicitudRepository.UpdateAsync(solicitudId, solicitud);

            return (true, "La solicitud fue rechazada correctamente.");
        }

        public async Task<(bool exito, string mensaje)> CancelarSolicitudAsync(
            int solicitudId, string emisorId)
        {
            var solicitud = await _solicitudRepository.GetById(solicitudId);
            if (solicitud == null)
                return (false, "Esta solicitud ya no se encuentra disponible.");

            if (solicitud.EmisorId != emisorId)
                return (false, "No posee permisos para realizar esta acción sobre la solicitud.");

            if (solicitud.Estado != EstadoSolicitud.EnEspera)
                return (false, "Esta solicitud ya fue respondida.");

            solicitud.Estado = EstadoSolicitud.Cancelada;
            solicitud.FechaCancelacion = DateTime.UtcNow;
            await _solicitudRepository.UpdateAsync(solicitudId, solicitud);

            return (true, "La solicitud fue cancelada correctamente.");
        }

        public async Task<bool> OcultarDelHistorialAsync(int solicitudId, string emisorId)
        {
            var solicitud = await _solicitudRepository.GetById(solicitudId);
            if (solicitud == null) return false;
            if (solicitud.EmisorId != emisorId) return false;
            if (solicitud.Estado != EstadoSolicitud.Aceptada &&
                solicitud.Estado != EstadoSolicitud.Rechazada) return false;
            if (solicitud.OcultaParaEmisor) return false;

            solicitud.OcultaParaEmisor = true;
            await _solicitudRepository.UpdateAsync(solicitudId, solicitud);
            return true;
        }

        public async Task<List<SolicitudAmistadDto>> GetPendientesRecibidosAsync(string receptorId)
        {
            var list = await _solicitudRepository.GetAllQuery()
                .Where(s => s.ReceptorId == receptorId &&
                            s.Estado == EstadoSolicitud.EnEspera)
                .OrderByDescending(s => s.FechaEnvio)
                .ToListAsync();

            return list.Select(MapToDto).ToList();
        }

        public async Task<List<SolicitudAmistadDto>> GetEnviadasAsync(string emisorId)
        {
            var list = await _solicitudRepository.GetAllQuery()
                .Where(s => s.EmisorId == emisorId &&
                            s.Estado != EstadoSolicitud.Cancelada &&
                            !s.OcultaParaEmisor)
                .OrderByDescending(s => s.FechaEnvio)
                .ToListAsync();

            return list.Select(MapToDto).ToList();
        }

        public async Task<int> ContarPendientesRecibidosAsync(string receptorId)
        {
            return await _solicitudRepository.GetAllQuery()
                .CountAsync(s => s.ReceptorId == receptorId &&
                                 s.Estado == EstadoSolicitud.EnEspera);
        }

        public async Task<bool> ExisteSolicitudPendienteAsync(
            string usuarioUnoId, string usuarioDosId)
        {
            return await _solicitudRepository.GetAllQuery()
                .AnyAsync(s => s.Estado == EstadoSolicitud.EnEspera &&
                               ((s.EmisorId == usuarioUnoId && s.ReceptorId == usuarioDosId) ||
                                (s.EmisorId == usuarioDosId && s.ReceptorId == usuarioUnoId)));
        }

        public async Task<List<string>> ObtenerUsuariosDisponiblesAsync(
            string usuarioId, List<string> amigosIds)
        {
            // Usuarios con solicitud pendiente en cualquier dirección
            var conSolicitudPendiente = await _solicitudRepository.GetAllQuery()
                .Where(s => s.Estado == EstadoSolicitud.EnEspera &&
                            (s.EmisorId == usuarioId || s.ReceptorId == usuarioId))
                .Select(s => s.EmisorId == usuarioId ? s.ReceptorId : s.EmisorId)
                .ToListAsync();

            // Excluir: el propio usuario, amigos actuales, con solicitud pendiente
            var excluidos = new HashSet<string>(amigosIds);
            excluidos.Add(usuarioId);
            excluidos.UnionWith(conSolicitudPendiente);

            return excluidos.ToList();
        }

        private static SolicitudAmistadDto MapToDto(SolicitudAmistad s) => new()
        {
            Id = s.Id,
            EmisorId = s.EmisorId,
            ReceptorId = s.ReceptorId,
            Estado = s.Estado,
            FechaEnvio = s.FechaEnvio,
            FechaRespuesta = s.FechaRespuesta,
            FechaCancelacion = s.FechaCancelacion,
            OcultaParaEmisor = s.OcultaParaEmisor
        };
    }
}