using AutoMapper;
using MascotasCostaRica.Application.Dtos;
using MascotasCostaRica.Domain.Entidades;
using MascotasCostaRica.Infrastructure.Repository;

namespace MascotasCostaRica.Application.Services;

public class MascotaServicio : IMascotaServicio
{
    private readonly IMascotaRepository _mascotaRepository;
    private readonly IMapper _mapper;

    public MascotaServicio(IMascotaRepository mascotaRepository, IMapper mapper)
    {
        _mascotaRepository = mascotaRepository;
        _mapper = mapper;
    }

    public async Task<List<MascotaDto>> ObtenerMascotasAsync(CancellationToken cancellationToken = default)
    {
        var mascotas = await _mascotaRepository.GetAllAsync(cancellationToken);
        return _mapper.Map<List<MascotaDto>>(mascotas);
    }

    public async Task<MascotaDto?> ObtenerMascotaPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var mascota = await _mascotaRepository.GetByIdAsync(id, cancellationToken);
        return mascota is null ? null : _mapper.Map<MascotaDto>(mascota);
    }

    public async Task<List<MascotaDto>> ObtenerMascotasPorDuenoAsync(int duenoId, CancellationToken cancellationToken = default)
    {
        var mascotas = await _mascotaRepository.ObtenerPorDuenoAsync(duenoId, cancellationToken);
        return _mapper.Map<List<MascotaDto>>(mascotas);
    }

    public async Task<Respuesta<MascotaDto>> CrearMascotaAsync(MascotaDto mascota, CancellationToken cancellationToken = default)
    {
        var respuesta = new Respuesta<MascotaDto>();

        if (mascota.Edad < 0)
        {
            respuesta.EsCorrecto = false;
            respuesta.Mensaje = "La edad de la mascota no puede ser negativa.";
            respuesta.Codigo = 400;
            return respuesta;
        }

        if (!await _mascotaRepository.ExisteDuenoAsync(mascota.DuenoId, cancellationToken))
        {
            respuesta.EsCorrecto = false;
            respuesta.Mensaje = "El dueño seleccionado no existe.";
            respuesta.Codigo = 400;
            return respuesta;
        }

        var entidad = _mapper.Map<Mascota>(mascota);
        if (!await _mascotaRepository.CreateAsync(entidad, cancellationToken))
        {
            respuesta.EsCorrecto = false;
            respuesta.Mensaje = "No se pudo registrar la mascota.";
            respuesta.Codigo = 500;
            return respuesta;
        }

        respuesta.Dato = _mapper.Map<MascotaDto>(entidad);
        respuesta.Mensaje = "Mascota registrada correctamente.";
        respuesta.Codigo = 201;
        return respuesta;
    }

    public async Task<Respuesta<MascotaDto>> ActualizarMascotaAsync(MascotaDto mascota, CancellationToken cancellationToken = default)
    {
        var respuesta = new Respuesta<MascotaDto>();

        if (mascota.Edad < 0)
        {
            respuesta.EsCorrecto = false;
            respuesta.Mensaje = "La edad de la mascota no puede ser negativa.";
            respuesta.Codigo = 400;
            return respuesta;
        }

        var existente = await _mascotaRepository.GetByIdAsync(mascota.Id, cancellationToken);
        if (existente is null)
        {
            respuesta.EsCorrecto = false;
            respuesta.Mensaje = "La mascota indicada no existe.";
            respuesta.Codigo = 404;
            return respuesta;
        }

        if (!await _mascotaRepository.ExisteDuenoAsync(mascota.DuenoId, cancellationToken))
        {
            respuesta.EsCorrecto = false;
            respuesta.Mensaje = "El dueño seleccionado no existe.";
            respuesta.Codigo = 400;
            return respuesta;
        }

        existente.Nombre = mascota.Nombre.Trim();
        existente.Especie = mascota.Especie.Trim();
        existente.Edad = mascota.Edad;
        existente.DuenoId = mascota.DuenoId;

        if (!await _mascotaRepository.UpdateAsync(existente, cancellationToken))
        {
            respuesta.EsCorrecto = false;
            respuesta.Mensaje = "No se pudo actualizar la mascota.";
            respuesta.Codigo = 500;
            return respuesta;
        }

        respuesta.Dato = _mapper.Map<MascotaDto>(existente);
        respuesta.Mensaje = "Mascota actualizada correctamente.";
        return respuesta;
    }

    public async Task<Respuesta<MascotaDto>> EliminarMascotaAsync(int id, CancellationToken cancellationToken = default)
    {
        var respuesta = new Respuesta<MascotaDto>();

        if (await _mascotaRepository.GetByIdAsync(id, cancellationToken) is null)
        {
            respuesta.EsCorrecto = false;
            respuesta.Mensaje = "La mascota indicada no existe.";
            respuesta.Codigo = 404;
            return respuesta;
        }

        if (!await _mascotaRepository.DeleteAsync(id, cancellationToken))
        {
            respuesta.EsCorrecto = false;
            respuesta.Mensaje = "No se pudo eliminar la mascota.";
            respuesta.Codigo = 500;
            return respuesta;
        }

        respuesta.Mensaje = "Mascota eliminada correctamente. Sus citas asociadas también se eliminan.";
        return respuesta;
    }
}
