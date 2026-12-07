using AutoMapper;
using MascotasCostaRica.Application.Dtos;
using MascotasCostaRica.Domain.Entidades;
using MascotasCostaRica.Infrastructure.Repository;

namespace MascotasCostaRica.Application.Services;

public class DuenoServicio : IDuenoServicio
{
    private readonly IDuenoRepository _duenoRepository;
    private readonly IMapper _mapper;

    public DuenoServicio(IDuenoRepository duenoRepository, IMapper mapper)
    {
        _duenoRepository = duenoRepository;
        _mapper = mapper;
    }

    public async Task<List<DuenoDto>> ObtenerDuenosAsync(CancellationToken cancellationToken = default)
    {
        var duenos = await _duenoRepository.GetAllAsync(cancellationToken);
        return _mapper.Map<List<DuenoDto>>(duenos);
    }

    public async Task<DuenoDto?> ObtenerDuenoPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var dueno = await _duenoRepository.GetByIdAsync(id, cancellationToken);
        return dueno is null ? null : _mapper.Map<DuenoDto>(dueno);
    }

    public async Task<Respuesta<DuenoDto>> CrearDuenoAsync(DuenoDto dueno, CancellationToken cancellationToken = default)
    {
        var respuesta = new Respuesta<DuenoDto>();
        var entidad = _mapper.Map<Dueno>(dueno);

        if (!await _duenoRepository.CreateAsync(entidad, cancellationToken))
        {
            respuesta.EsCorrecto = false;
            respuesta.Mensaje = "No se pudo registrar el dueño.";
            respuesta.Codigo = 500;
            return respuesta;
        }

        respuesta.Dato = _mapper.Map<DuenoDto>(entidad);
        respuesta.Mensaje = "Dueño registrado correctamente.";
        respuesta.Codigo = 201;
        return respuesta;
    }

    public async Task<Respuesta<DuenoDto>> ActualizarDuenoAsync(DuenoDto dueno, CancellationToken cancellationToken = default)
    {
        var respuesta = new Respuesta<DuenoDto>();
        var existente = await _duenoRepository.GetByIdAsync(dueno.Id, cancellationToken);

        if (existente is null)
        {
            respuesta.EsCorrecto = false;
            respuesta.Mensaje = "El dueño indicado no existe.";
            respuesta.Codigo = 404;
            return respuesta;
        }

        if (await _duenoRepository.TieneMascotasAsync(dueno.Id, cancellationToken))
        {
            respuesta.EsCorrecto = false;
            respuesta.Mensaje = "No se puede editar el dueño mientras tenga mascotas registradas.";
            respuesta.Codigo = 409;
            return respuesta;
        }

        existente.Nombre = dueno.Nombre.Trim();
        existente.Telefono = dueno.Telefono.Trim();

        if (!await _duenoRepository.UpdateAsync(existente, cancellationToken))
        {
            respuesta.EsCorrecto = false;
            respuesta.Mensaje = "No se pudo actualizar el dueño.";
            respuesta.Codigo = 500;
            return respuesta;
        }

        respuesta.Dato = _mapper.Map<DuenoDto>(existente);
        respuesta.Mensaje = "Dueño actualizado correctamente.";
        return respuesta;
    }

    public async Task<Respuesta<DuenoDto>> EliminarDuenoAsync(int id, CancellationToken cancellationToken = default)
    {
        var respuesta = new Respuesta<DuenoDto>();

        if (await _duenoRepository.GetByIdAsync(id, cancellationToken) is null)
        {
            respuesta.EsCorrecto = false;
            respuesta.Mensaje = "El dueño indicado no existe.";
            respuesta.Codigo = 404;
            return respuesta;
        }

        if (await _duenoRepository.TieneMascotasAsync(id, cancellationToken))
        {
            respuesta.EsCorrecto = false;
            respuesta.Mensaje = "No se puede eliminar el dueño porque tiene mascotas registradas.";
            respuesta.Codigo = 409;
            return respuesta;
        }

        if (!await _duenoRepository.DeleteAsync(id, cancellationToken))
        {
            respuesta.EsCorrecto = false;
            respuesta.Mensaje = "No se pudo eliminar el dueño.";
            respuesta.Codigo = 500;
            return respuesta;
        }

        respuesta.Mensaje = "Dueño eliminado correctamente.";
        return respuesta;
    }
}
