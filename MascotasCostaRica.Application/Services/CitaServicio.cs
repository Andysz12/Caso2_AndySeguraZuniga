using AutoMapper;
using MascotasCostaRica.Application.Dtos;
using MascotasCostaRica.Domain.Entidades;
using MascotasCostaRica.Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace MascotasCostaRica.Application.Services;

public class CitaServicio : ICitaServicio
{
    private readonly ICitaRepository _citaRepository;
    private readonly IMapper _mapper;

    public CitaServicio(ICitaRepository citaRepository, IMapper mapper)
    {
        _citaRepository = citaRepository;
        _mapper = mapper;
    }

    public async Task<List<CitaDto>> ObtenerCitasAsync(CancellationToken cancellationToken = default)
    {
        var citas = await _citaRepository.GetAllAsync(cancellationToken);
        return _mapper.Map<List<CitaDto>>(citas);
    }

    public async Task<List<CitaDto>> ObtenerCitasFuturasAsync(CancellationToken cancellationToken = default)
    {
        var citas = await _citaRepository.ObtenerCitasFuturasAsync(DateTime.Now, cancellationToken);
        return _mapper.Map<List<CitaDto>>(citas);
    }

    public async Task<List<CitaDto>> ObtenerHistorialPorMascotaAsync(int mascotaId, CancellationToken cancellationToken = default)
    {
        var citas = await _citaRepository.ObtenerHistorialPorMascotaAsync(mascotaId, cancellationToken);
        return _mapper.Map<List<CitaDto>>(citas);
    }

    public async Task<Respuesta<CitaDto>> AgendarCitaAsync(CitaDto cita, CancellationToken cancellationToken = default)
    {
        var respuesta = new Respuesta<CitaDto>();

        if (!cita.FechaHora.HasValue)
        {
            respuesta.EsCorrecto = false;
            respuesta.Mensaje = "La fecha y hora de la cita son obligatorias.";
            respuesta.Codigo = 400;
            return respuesta;
        }

        if (!await _citaRepository.ExisteMascotaAsync(cita.MascotaId, cancellationToken))
        {
            respuesta.EsCorrecto = false;
            respuesta.Mensaje = "La mascota seleccionada no existe.";
            respuesta.Codigo = 400;
            return respuesta;
        }

        if (await _citaRepository.ExisteCitaDuplicadaAsync(cita.MascotaId, cita.FechaHora.Value, cancellationToken))
        {
            respuesta.EsCorrecto = false;
            respuesta.Mensaje = "La mascota ya tiene una cita registrada en esa fecha y hora.";
            respuesta.Codigo = 409;
            return respuesta;
        }

        var entidad = _mapper.Map<Cita>(cita);

        try
        {
            if (!await _citaRepository.CreateAsync(entidad, cancellationToken))
            {
                respuesta.EsCorrecto = false;
                respuesta.Mensaje = "No se pudo registrar la cita.";
                respuesta.Codigo = 500;
                return respuesta;
            }
        }
        catch (DbUpdateException)
        {
            // El índice único de SQL Server protege también ante dos solicitudes simultáneas.
            respuesta.EsCorrecto = false;
            respuesta.Mensaje = "La mascota ya tiene una cita registrada en esa fecha y hora.";
            respuesta.Codigo = 409;
            return respuesta;
        }

        respuesta.Dato = _mapper.Map<CitaDto>(entidad);
        respuesta.Mensaje = "Cita agendada correctamente.";
        respuesta.Codigo = 201;
        return respuesta;
    }
}
