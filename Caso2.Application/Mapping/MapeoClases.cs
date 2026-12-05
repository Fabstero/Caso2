using AutoMapper;
using Caso2.Application.Dtos;
using Caso2.Domain.Entidades;

namespace Caso2.Application.Mapping;

public class MapeoClases : Profile
{
    public MapeoClases()
    {
        CreateMap<Dueno, DuenoDto>()
            .ForMember(dest => dest.CantidadMascotas, opt => opt.Ignore())
            .ReverseMap()
            .ForMember(dest => dest.Mascotas, opt => opt.Ignore());

        CreateMap<Mascota, MascotaDto>()
            .ForMember(dest => dest.NombreDueno, opt => opt.MapFrom(src => src.Dueno != null ? src.Dueno.Nombre : string.Empty))
            .ForMember(dest => dest.TelefonoDueno, opt => opt.MapFrom(src => src.Dueno != null ? src.Dueno.Telefono : string.Empty))
            .ForMember(dest => dest.CantidadCitas, opt => opt.Ignore())
            .ReverseMap()
            .ForMember(dest => dest.Dueno, opt => opt.Ignore())
            .ForMember(dest => dest.CitasMedicas, opt => opt.Ignore());

        CreateMap<CitaMedica, CitaMedicaDto>()
            .ForMember(dest => dest.NombreMascota, opt => opt.MapFrom(src => src.Mascota != null ? src.Mascota.Nombre : string.Empty))
            .ForMember(dest => dest.EspecieMascota, opt => opt.MapFrom(src => src.Mascota != null ? src.Mascota.Especie : string.Empty))
            .ForMember(dest => dest.IdDueno, opt => opt.MapFrom(src => src.Mascota != null ? src.Mascota.IdDueno : 0))
            .ForMember(dest => dest.NombreDueno, opt => opt.MapFrom(src => src.Mascota != null && src.Mascota.Dueno != null ? src.Mascota.Dueno.Nombre : string.Empty))
            .ForMember(dest => dest.TelefonoDueno, opt => opt.MapFrom(src => src.Mascota != null && src.Mascota.Dueno != null ? src.Mascota.Dueno.Telefono : string.Empty))
            .ForMember(dest => dest.EsFutura, opt => opt.MapFrom(src => src.FechaHora >= DateTime.Now))
            .ReverseMap()
            .ForMember(dest => dest.Mascota, opt => opt.Ignore());
    }
}
