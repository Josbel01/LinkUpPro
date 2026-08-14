using AutoMapper;
using LinkUpPro.Core.Application.DTOs.Reaccion;
using LinkUpPro.Core.Application.Interfaces.Services;
using LinkUpPro.Core.Domain.Common.Enums;
using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LinkUpPro.Core.Application.Services
{
    public class ReaccionService : GenericService<Reaccion, ReaccionDto>, IReaccionService
    {
        private readonly IReaccionRepository _reaccionRepository;
        private readonly IMapper _mapper;

        public ReaccionService(IReaccionRepository reaccionRepository, IMapper mapper)
            : base(reaccionRepository, mapper)
        {
            _reaccionRepository = reaccionRepository;
            _mapper = mapper;
        }

        public async Task<ReaccionDto?> GetByUsuarioYPublicacionAsync(string usuarioId, int publicacionId)
        {
            var reaccion = await _reaccionRepository.GetAllQuery()
                .FirstOrDefaultAsync(r => r.UsuarioId == usuarioId && r.PublicacionId == publicacionId);

            if (reaccion == null) return null;
            return _mapper.Map<ReaccionDto>(reaccion);
        }

        public async Task<ReaccionDto?> RegistrarOActualizarAsync(string usuarioId, int publicacionId, TipoReaccion tipo)
        {
            var existing = await _reaccionRepository.GetAllQuery()
                .FirstOrDefaultAsync(r => r.UsuarioId == usuarioId && r.PublicacionId == publicacionId);

            if (existing != null)
            {
                existing.TipoReaccion = tipo;
                var updated = await _reaccionRepository.UpdateAsync(existing.Id, existing);
                return updated == null ? null : _mapper.Map<ReaccionDto>(updated);
            }
            else
            {
                var nueva = new Reaccion
                {
                    UsuarioId = usuarioId,
                    PublicacionId = publicacionId,
                    TipoReaccion = tipo,
                    FechaCreacion = DateTime.UtcNow
                };
                var result = await _reaccionRepository.AddAsync(nueva);
                return result == null ? null : _mapper.Map<ReaccionDto>(result);
            }
        }

        public async Task<bool> EliminarReaccionAsync(string usuarioId, int publicacionId)
        {
            var reaccion = await _reaccionRepository.GetAllQuery()
                .FirstOrDefaultAsync(r => r.UsuarioId == usuarioId && r.PublicacionId == publicacionId);

            if (reaccion == null) return false;
            await _reaccionRepository.DeleteAsync(reaccion.Id);
            return true;
        }

        public async Task<int> ContarMeGustaAsync(int publicacionId)
        {
            return await _reaccionRepository.GetAllQuery()
                .CountAsync(r => r.PublicacionId == publicacionId && r.TipoReaccion == TipoReaccion.MeGusta);
        }

        public async Task<int> ContarNoMeGustaAsync(int publicacionId)
        {
            return await _reaccionRepository.GetAllQuery()
                .CountAsync(r => r.PublicacionId == publicacionId && r.TipoReaccion == TipoReaccion.NoMeGusta);
        }
    }
}