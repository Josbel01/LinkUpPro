using LinkUpPro.Core.Application.DTOs.Notificacion;
using LinkUpPro.Core.Application.Interfaces.Services;
using LinkUpPro.Core.Domain.Common.Enums;
using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LinkUpPro.Core.Application.Services
{
    public class NotificacionService : INotificacionService
    {
        private readonly INotificacionRepository _notificacionRepository;
        private readonly IAccountService _accountService;

        public NotificacionService(
            INotificacionRepository notificacionRepository,
            IAccountService accountService)
        {
            _notificacionRepository = notificacionRepository;
            _accountService = accountService;
        }

        public async Task GenerarNotificacionComentarioAsync(
            string emisorId, int publicacionId, string autorPublicacionId)
        {
            // No generar si el emisor es el mismo destinatario
            if (emisorId == autorPublicacionId) return;

            var notificacion = new Notificacion
            {
                UsuarioDestinatarioId = autorPublicacionId,
                UsuarioEmisorId = emisorId,
                TipoNotificacion = TipoNotificacion.Comentario,
                PublicacionId = publicacionId,
                ComentarioId = null,
                Leida = false,
                FechaCreacion = DateTime.UtcNow
            };

            await _notificacionRepository.AddAsync(notificacion);
        }

        public async Task GenerarNotificacionRespuestaAsync(
            string emisorId, int comentarioId, string autorComentarioId, int publicacionId)
        {
            if (emisorId == autorComentarioId) return;

            var notificacion = new Notificacion
            {
                UsuarioDestinatarioId = autorComentarioId,
                UsuarioEmisorId = emisorId,
                TipoNotificacion = TipoNotificacion.Respuesta,
                PublicacionId = publicacionId,
                ComentarioId = comentarioId,
                Leida = false,
                FechaCreacion = DateTime.UtcNow
            };

            await _notificacionRepository.AddAsync(notificacion);
        }

        public async Task GenerarNotificacionReaccionAsync(
            string emisorId, int publicacionId, string autorPublicacionId)
        {
            if (emisorId == autorPublicacionId) return;

            // Verificar si ya existe una notificacion de reaccion del mismo emisor
            // para esta publicacion — actualizarla en vez de duplicar
            var existing = await _notificacionRepository.GetAllQuery()
                .FirstOrDefaultAsync(n =>
                    n.UsuarioEmisorId == emisorId &&
                    n.PublicacionId == publicacionId &&
                    n.TipoNotificacion == TipoNotificacion.Reaccion);

            if (existing != null)
            {
                existing.Leida = false;
                existing.FechaCreacion = DateTime.UtcNow;
                await _notificacionRepository.UpdateAsync(existing.Id, existing);
                return;
            }

            var notificacion = new Notificacion
            {
                UsuarioDestinatarioId = autorPublicacionId,
                UsuarioEmisorId = emisorId,
                TipoNotificacion = TipoNotificacion.Reaccion,
                PublicacionId = publicacionId,
                ComentarioId = null,
                Leida = false,
                FechaCreacion = DateTime.UtcNow
            };

            await _notificacionRepository.AddAsync(notificacion);
        }

        public async Task<List<NotificacionDto>> GetByDestinatarioAsync(string usuarioId)
        {
            var notificaciones = await _notificacionRepository.GetAllQuery()
                .Where(n => n.UsuarioDestinatarioId == usuarioId)
                .OrderByDescending(n => n.FechaCreacion)
                .ToListAsync();

            // Obtener datos de emisores
            var emisorIds = notificaciones.Select(n => n.UsuarioEmisorId).Distinct().ToList();
            var emisores = await _accountService.ObtenerUsuariosPorIdsAsync(emisorIds);
            var emisoresDict = emisores.ToDictionary(e => e.Id);

            return notificaciones.Select(n =>
            {
                emisoresDict.TryGetValue(n.UsuarioEmisorId, out var emisor);
                return new NotificacionDto
                {
                    Id = n.Id,
                    UsuarioDestinatarioId = n.UsuarioDestinatarioId,
                    UsuarioEmisorId = n.UsuarioEmisorId,
                    TipoNotificacion = n.TipoNotificacion,
                    PublicacionId = n.PublicacionId,
                    ComentarioId = n.ComentarioId,
                    Leida = n.Leida,
                    FechaCreacion = n.FechaCreacion,
                    EmisorNombreUsuario = emisor?.NombreUsuario,
                    EmisorFotoPerfil = emisor?.FotoPerfil
                };
            }).ToList();
        }

        public async Task<int> ContarNoLeidasAsync(string usuarioId)
        {
            return await _notificacionRepository.GetAllQuery()
                .CountAsync(n => n.UsuarioDestinatarioId == usuarioId && !n.Leida);
        }

        public async Task MarcarComoLeidaAsync(int notificacionId, string usuarioId)
        {
            var notificacion = await _notificacionRepository.GetById(notificacionId);
            if (notificacion == null || notificacion.UsuarioDestinatarioId != usuarioId)
                return;

            notificacion.Leida = true;
            await _notificacionRepository.UpdateAsync(notificacionId, notificacion);
        }

        public async Task MarcarTodasComoLeidasAsync(string usuarioId)
        {
            var noLeidas = await _notificacionRepository.GetAllQuery()
                .Where(n => n.UsuarioDestinatarioId == usuarioId && !n.Leida)
                .ToListAsync();

            // Marcar todas en memoria primero, luego actualizar
            foreach (var n in noLeidas)
            {
                n.Leida = true;
            }

            // Actualizar una por una con async
            foreach (var n in noLeidas)
            {
                await _notificacionRepository.UpdateAsync(n.Id, n);
            }
        }
    }
}
