using AutoMapper;
using LinkUpPro.Core.Application.DTOs.Publicacion;
using LinkUpPro.Core.Application.Interfaces.Services;
using LinkUpPro.Core.Domain.Common.Enums;
using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LinkUpPro.Core.Application.Services
{
    public class PublicacionService : GenericService<Publicacion, PublicacionDto>, IPublicacionService
    {
        private readonly IPublicacionRepository _publicacionRepository;
        private readonly IMapper _mapper;

        public PublicacionService(IPublicacionRepository publicacionRepository, IMapper mapper)
            : base(publicacionRepository, mapper)
        {
            _publicacionRepository = publicacionRepository;
            _mapper = mapper;
        }

        public async Task<List<PublicacionDto>> GetByUsuarioIdAsync(string usuarioId)
        {
            var query = _publicacionRepository.GetAllQuery()
                .Where(p => p.UsuarioId == usuarioId && !p.Eliminada)
                .OrderByDescending(p => p.FechaCreacion);

            var list = await query.ToListAsync();
            return _mapper.Map<List<PublicacionDto>>(list);
        }

        public async Task<List<PublicacionDto>> GetPublicacionesActivasDeAmigosAsync(
            string usuarioId, List<string> amigosIds)
        {
            var query = _publicacionRepository.GetAllQuery()
                .Where(p => amigosIds.Contains(p.UsuarioId)
                         && !p.Eliminada
                         && p.Privacidad == Privacidad.SoloAmigos)
                .OrderByDescending(p => p.FechaCreacion);

            var list = await query.ToListAsync();
            return _mapper.Map<List<PublicacionDto>>(list);
        }

        public async Task<PublicacionDto?> GetByIdActivaAsync(int id)
        {
            var pub = await _publicacionRepository.GetAllQuery()
                .FirstOrDefaultAsync(p => p.Id == id && !p.Eliminada);

            if (pub == null) return null;
            return _mapper.Map<PublicacionDto>(pub);
        }

        public async Task<bool> EliminarLogicoAsync(int id, string usuarioId)
        {
            var pub = await _publicacionRepository.GetById(id);
            if (pub == null || pub.UsuarioId != usuarioId) return false;

            pub.Eliminada = true;
            pub.FechaModificacion = DateTime.UtcNow;
            await _publicacionRepository.UpdateAsync(id, pub);
            return true;
        }

        public async Task<PublicacionDto?> GuardarAsync(GuardarPublicacionDto dto)
        {
            var publicacion = new Publicacion
            {
                UsuarioId = dto.UsuarioId,
                Contenido = dto.Contenido.Trim(),
                TipoContenido = dto.TipoContenido,
                ImagenPath = dto.ImagenPath,
                EnlaceYouTube = dto.EnlaceYouTube,
                Privacidad = dto.Privacidad,
                PermiteComentarios = dto.PermiteComentarios,
                FechaCreacion = DateTime.UtcNow,
                Eliminada = false
            };

            var result = await _publicacionRepository.AddAsync(publicacion);
            if (result == null) return null;
            return _mapper.Map<PublicacionDto>(result);
        }
        

        public async Task<PublicacionDto?> ActualizarAsync(GuardarPublicacionDto dto)
        {
            var pub = await _publicacionRepository.GetById(dto.Id);
            if (pub == null || pub.UsuarioId != dto.UsuarioId) return null;

            pub.Contenido = dto.Contenido.Trim();
            pub.TipoContenido = dto.TipoContenido;
            pub.ImagenPath = dto.ImagenPath;
            pub.EnlaceYouTube = dto.EnlaceYouTube;
            pub.Privacidad = dto.Privacidad;
            pub.PermiteComentarios = dto.PermiteComentarios;
            pub.FechaModificacion = DateTime.UtcNow;

            var result = await _publicacionRepository.UpdateAsync(dto.Id, pub);
            if (result == null) return null;
            return _mapper.Map<PublicacionDto>(result);
        }

        public async Task<(bool tieneAcceso, string mensaje)> ValidarAccesoAsync(
      int publicacionId, string usuarioId, List<string> amigosIds)
        {
            var pub = await _publicacionRepository.GetById(publicacionId);

            if (pub == null || pub.Eliminada)
                return (false, "No posee permisos para visualizar esta publicación.");

            // El autor siempre tiene acceso a su propia publicación
            if (pub.UsuarioId == usuarioId)
                return (true, "");

            // Solo yo — nadie más tiene acceso
            if (pub.Privacidad == Privacidad.SoloYo)
                return (false, "No posee permisos para visualizar esta publicación.");

            // Solo amigos — validar amistad activa
            if (pub.Privacidad == Privacidad.SoloAmigos)
            {
                if (amigosIds.Contains(pub.UsuarioId))
                    return (true, "");
                return (false, "No posee permisos para visualizar esta publicación.");
            }

            return (false, "No posee permisos para visualizar esta publicación.");
        }
    }
}