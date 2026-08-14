using AutoMapper;
using LinkUpPro.Core.Application.DTOs.Comentario;
using LinkUpPro.Core.Application.Interfaces.Services;
using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LinkUpPro.Core.Application.Services
{
    public class ComentarioService : GenericService<Comentario, ComentarioDto>, IComentarioService
    {
        private readonly IComentarioRepository _comentarioRepository;
        private readonly IMapper _mapper;

        public ComentarioService(IComentarioRepository comentarioRepository, IMapper mapper)
            : base(comentarioRepository, mapper)
        {
            _comentarioRepository = comentarioRepository;
            _mapper = mapper;
        }

        public async Task<List<ComentarioDto>> GetByPublicacionIdAsync(int publicacionId)
        {
            var list = await _comentarioRepository.GetAllQuery()
                .Where(c => c.PublicacionId == publicacionId)
                .OrderBy(c => c.FechaCreacion)
                .ToListAsync();

            return _mapper.Map<List<ComentarioDto>>(list);
        }

        public async Task<ComentarioDto?> GuardarAsync(GuardarComentarioDto dto)
        {
            var comentario = new Comentario
            {
                UsuarioId = dto.UsuarioId,
                PublicacionId = dto.PublicacionId,
                ComentarioPadreId = dto.ComentarioPadreId,
                Contenido = dto.Contenido.Trim(),
                FechaCreacion = DateTime.UtcNow,
                Eliminado = false
            };

            var result = await _comentarioRepository.AddAsync(comentario);
            if (result == null) return null;
            return _mapper.Map<ComentarioDto>(result);
        }

        public async Task<bool> EliminarLogicoAsync(int id, string usuarioId)
        {
            var comentario = await _comentarioRepository.GetById(id);
            if (comentario == null || comentario.UsuarioId != usuarioId) return false;

            // Verificar si tiene respuestas activas
            bool tieneRespuestas = await _comentarioRepository.GetAllQuery()
                .AnyAsync(c => c.ComentarioPadreId == id && !c.Eliminado);

            if (tieneRespuestas)
            {
                // Tiene respuestas — solo marcar como eliminado pero conservar estructura
                // Las respuestas hijas siguen visibles
                comentario.Eliminado = true;
                comentario.Contenido = "";
                comentario.FechaModificacion = DateTime.UtcNow;
                await _comentarioRepository.UpdateAsync(id, comentario);
            }
            else
            {
                // No tiene respuestas — eliminar físicamente
                await _comentarioRepository.DeleteAsync(id);
            }

            return true;
        }

        public async Task<ComentarioDto?> ActualizarAsync(GuardarComentarioDto dto)
        {
            var comentario = await _comentarioRepository.GetById(dto.Id);
            if (comentario == null || comentario.UsuarioId != dto.UsuarioId) return null;

            comentario.Contenido = dto.Contenido.Trim();
            comentario.FechaModificacion = DateTime.UtcNow;

            var result = await _comentarioRepository.UpdateAsync(dto.Id, comentario);
            if (result == null) return null;
            return _mapper.Map<ComentarioDto>(result);
        }
    }
}