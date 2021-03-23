using AutoMapper;
using Base.Web.Data.Dtos;
using Base.Web.Data.Entities;

namespace Base.Web.Utilities
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Sistema, SistemaDto>().ReverseMap();
            CreateMap<Usuario, UsuarioDto>().ReverseMap();
        }
    }
}
