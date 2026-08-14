using LinkUpPro.Core.Application.DTOs.Amistad;
using LinkUpPro.Core.Application.Interfaces.Services;
using LinkUpPro.Core.Domain.Common.Enums;
using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LinkUpPro.Core.Application.Services
{
    public class AmistadService : IAmistadService
    {
        private readonly IAmistadRepository _amistadRepository;

        public AmistadService(IAmistadRepository amistadRepository)
        {
            _amistadRepository = amistadRepository;
        }

        public async Task<bool> SonAmigosAsync(string usuarioUnoId, string usuarioDosId)
        {
            return await _amistadRepository.GetAllQuery()
                .AnyAsync(a =>
                    a.Estado == EstadoAmistad.Activa &&
                    ((a.UsuarioUnoId == usuarioUnoId && a.UsuarioDosId == usuarioDosId) ||
                     (a.UsuarioUnoId == usuarioDosId && a.UsuarioDosId == usuarioUnoId)));
        }

        public async Task<List<string>> ObtenerAmigosIdsAsync(string usuarioId)
        {
            var amistades = await _amistadRepository.GetAllQuery()
                .Where(a => a.Estado == EstadoAmistad.Activa &&
                            (a.UsuarioUnoId == usuarioId || a.UsuarioDosId == usuarioId))
                .ToListAsync();

            return amistades
                .Select(a => a.UsuarioUnoId == usuarioId ? a.UsuarioDosId : a.UsuarioUnoId)
                .ToList();
        }

        public async Task<AmistadDto?> ObtenerAmistadAsync(string usuarioUnoId, string usuarioDosId)
        {
            var amistad = await _amistadRepository.GetAllQuery()
                .FirstOrDefaultAsync(a =>
                    (a.UsuarioUnoId == usuarioUnoId && a.UsuarioDosId == usuarioDosId) ||
                    (a.UsuarioUnoId == usuarioDosId && a.UsuarioDosId == usuarioUnoId));

            if (amistad == null) return null;

            return new AmistadDto
            {
                Id = amistad.Id,
                UsuarioUnoId = amistad.UsuarioUnoId,
                UsuarioDosId = amistad.UsuarioDosId,
                Estado = amistad.Estado,
                FechaCreacion = amistad.FechaCreacion,
                FechaModificacion = amistad.FechaModificacion
            };
        }

        public async Task<bool> EliminarAmistadAsync(int amistadId, string usuarioId)
        {
            var amistad = await _amistadRepository.GetById(amistadId);
            if (amistad == null) return false;
            if (amistad.UsuarioUnoId != usuarioId && amistad.UsuarioDosId != usuarioId)
                return false;
            if (amistad.Estado != EstadoAmistad.Activa) return false;

            amistad.Estado = EstadoAmistad.Eliminada;
            amistad.FechaModificacion = DateTime.UtcNow;
            await _amistadRepository.UpdateAsync(amistadId, amistad);
            return true;
        }

        public async Task<AmistadDto?> CrearOReactivarAsync(string usuarioUnoId, string usuarioDosId)
        {
            var existing = await _amistadRepository.GetAllQuery()
                .FirstOrDefaultAsync(a =>
                    (a.UsuarioUnoId == usuarioUnoId && a.UsuarioDosId == usuarioDosId) ||
                    (a.UsuarioUnoId == usuarioDosId && a.UsuarioDosId == usuarioUnoId));

            if (existing != null)
            {
                existing.Estado = EstadoAmistad.Activa;
                existing.FechaModificacion = DateTime.UtcNow;
                var updated = await _amistadRepository.UpdateAsync(existing.Id, existing);
                if (updated == null) return null;
                return MapToDto(updated);
            }

            try
            {
                var nueva = new Amistad
                {
                    UsuarioUnoId = usuarioUnoId,
                    UsuarioDosId = usuarioDosId,
                    Estado = EstadoAmistad.Activa,
                    FechaCreacion = DateTime.UtcNow
                };
                var result = await _amistadRepository.AddAsync(nueva);
                if (result == null) return null;
                return MapToDto(result);
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException)
            {
                // El índice único de Amistad evitó un duplicado — recuperar la existente
                var recienCreada = await _amistadRepository.GetAllQuery()
                    .FirstOrDefaultAsync(a =>
                        (a.UsuarioUnoId == usuarioUnoId && a.UsuarioDosId == usuarioDosId) ||
                        (a.UsuarioUnoId == usuarioDosId && a.UsuarioDosId == usuarioUnoId));

                return recienCreada == null ? null : MapToDto(recienCreada);
            }
        }

        public async Task<int> ContarAmigosEnComunAsync(string usuarioUnoId, string usuarioDosId)
        {
            var amigosUno = await ObtenerAmigosIdsAsync(usuarioUnoId);
            var amigosDos = await ObtenerAmigosIdsAsync(usuarioDosId);
            return amigosUno
                .Intersect(amigosDos)
                .Count(id => id != usuarioUnoId && id != usuarioDosId);
        }

        public async Task<List<string>> ObtenerAmigosEnComunIdsAsync(
            string usuarioUnoId, string usuarioDosId)
        {
            var amigosUno = await ObtenerAmigosIdsAsync(usuarioUnoId);
            var amigosDos = await ObtenerAmigosIdsAsync(usuarioDosId);
            return amigosUno
                .Intersect(amigosDos)
                .Where(id => id != usuarioUnoId && id != usuarioDosId)
                .ToList();
        }

        private static AmistadDto MapToDto(Amistad a) => new()
        {
            Id = a.Id,
            UsuarioUnoId = a.UsuarioUnoId,
            UsuarioDosId = a.UsuarioDosId,
            Estado = a.Estado,
            FechaCreacion = a.FechaCreacion,
            FechaModificacion = a.FechaModificacion
        };
    }
}