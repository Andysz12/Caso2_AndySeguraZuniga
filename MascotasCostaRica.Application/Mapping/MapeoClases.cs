using AutoMapper;
using MascotasCostaRica.Application.Dtos;
using MascotasCostaRica.Domain.Entidades;

namespace MascotasCostaRica.Application.Mapping;

public class MapeoClases : Profile
{
    public MapeoClases()
    {
        CreateMap<Dueno, DuenoDto>().ReverseMap();

        CreateMap<Mascota, MascotaDto>()
            .ForMember(destino => destino.NombreDueno,
                opciones => opciones.MapFrom(origen => origen.Dueno != null ? origen.Dueno.Nombre : null));

        CreateMap<MascotaDto, Mascota>()
            .ForMember(destino => destino.Dueno, opciones => opciones.Ignore())
            .ForMember(destino => destino.Citas, opciones => opciones.Ignore());

        CreateMap<Cita, CitaDto>()
            .ForMember(destino => destino.NombreMascota,
                opciones => opciones.MapFrom(origen => origen.Mascota != null ? origen.Mascota.Nombre : null))
            .ForMember(destino => destino.EspecieMascota,
                opciones => opciones.MapFrom(origen => origen.Mascota != null ? origen.Mascota.Especie : null));

        CreateMap<CitaDto, Cita>()
            .ForMember(destino => destino.FechaHora,
                opciones => opciones.MapFrom(origen => origen.FechaHora!.Value))
            .ForMember(destino => destino.Mascota, opciones => opciones.Ignore());
    }
}
