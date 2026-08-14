using AutoMapper;
using LinkUpPro.Core.Application.DTOs.Comentario;
using LinkUpPro.Core.Application.DTOs.Publicacion;
using LinkUpPro.Core.Application.DTOs.Reaccion;
using LinkUpPro.Core.Domain.Entities;

namespace LinkUpPro.Core.Application.Mappings
{
    public class PublicacionMappingProfile : Profile
    {
        public PublicacionMappingProfile()
        {
            CreateMap<Publicacion, PublicacionDto>().ReverseMap();
            CreateMap<Publicacion, GuardarPublicacionDto>().ReverseMap();
            CreateMap<Comentario, ComentarioDto>().ReverseMap();
            CreateMap<Comentario, GuardarComentarioDto>().ReverseMap();
            CreateMap<Reaccion, ReaccionDto>().ReverseMap();
        }
    }
}