using FlotaVehicular.Application.DTO;
using FlotaVehicular.Application.Interfaces;
using FlotaVehicular.Application.Mapper;
using FlotaVehicular.Domain.DTO.PatternResult;
using FlotaVehicular.Domain.Entities;
using FlotaVehicular.Domain.Exceptions;
using FlotaVehicular.Infrastructure.Interfaces;
using MapsterMapper;
using System.ComponentModel.DataAnnotations;

namespace FlotaVehicular.Application.Implementation;

public class TecnicoService : ITecnicoService
{
    private readonly ITecnicoRepository _repository;
    private readonly IMapper _mapper;

    public TecnicoService(
        ITecnicoRepository repository,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    // GET ALL
    public async Task<Result<IEnumerable<TecnicoListDto>>> GetAllAsync(
        TecnicoFiltroDto filtro)
    {
        var tecnicos = await _repository.GetAllAsync(
            filtro.Disponibilidad,
            filtro.IdEspecialidad);

        var data = _mapper.Map<IEnumerable<TecnicoListDto>>(
            tecnicos);

        return Result<IEnumerable<TecnicoListDto>>.Success(data);
    }

    // GET BY ID
    public async Task<Result<TecnicoDetailDto>> GetByIdAsync(int id)
    {
        var tecnico = await _repository.GetByIdAsync(id);

        if (tecnico is null)
            return Result<TecnicoDetailDto>.Failure(
                404, "Not Found", $"El técnico {id} no existe.");

        var data = _mapper.Map<TecnicoDetailDto>(tecnico);

        return Result<TecnicoDetailDto>.Success(data);
    }

    // CREATE
    public async Task<Result<TecnicoDetailDto>> AddAsync(
        TecnicoCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.NombreCompleto) ||
            string.IsNullOrWhiteSpace(dto.Identificacion))
            return Result<TecnicoDetailDto>.Failure(
                400, "Bad Request",
                "El nombre y la identificación son obligatorios.");

        string identificacion = dto.Identificacion.Trim();

        if (await _repository.ExisteIdentificacionAsync(identificacion))
            return Result<TecnicoDetailDto>.Failure(
                409, "Conflict",
                "Ya existe un técnico con esa identificación.");

        var tecnico = _mapper.Map<Tecnico>(dto);

        tecnico.NombreCompleto = dto.NombreCompleto.Trim();
        tecnico.Identificacion = identificacion;
        tecnico.Activo = true;

        var creado = await _repository.AddAsync(tecnico);

        var data = _mapper.Map<TecnicoDetailDto>(creado);

        return Result<TecnicoDetailDto>.Success(
            data, 201, "Created",
            "Técnico registrado correctamente.");
    }

    // UPDATE
    public async Task<Result<TecnicoDetailDto>> UpdateAsync(
        int id, TecnicoUpdateDto dto)
    {
        var existente = await _repository.GetByIdAsync(id);

        if (existente is null)
            return Result<TecnicoDetailDto>.Failure(
                404, "Not Found", $"El técnico {id} no existe.");

        if (string.IsNullOrWhiteSpace(dto.NombreCompleto) ||
            string.IsNullOrWhiteSpace(dto.Identificacion))
            return Result<TecnicoDetailDto>.Failure(
                400, "Bad Request",
                "El nombre y la identificación son obligatorios.");

        string identificacion = dto.Identificacion.Trim();

        if (await _repository.ExisteIdentificacionAsync(
            identificacion, id))
            return Result<TecnicoDetailDto>.Failure(
                409, "Conflict",
                "Ya existe un técnico con esa identificación.");

        var tecnico = _mapper.Map<Tecnico>(dto);

        tecnico.IdTecnico = id;
        tecnico.NombreCompleto = dto.NombreCompleto.Trim();
        tecnico.Identificacion = identificacion;
        tecnico.Activo = existente.Activo;

        if (!await _repository.UpdateAsync(tecnico))
            return Result<TecnicoDetailDto>.Failure(
                404, "Not Found", $"El técnico {id} no existe.");

        var actualizado = await _repository.GetByIdAsync(id);

        if (actualizado is null)
            return Result<TecnicoDetailDto>.Failure(
                404, "Not Found", $"El técnico {id} no existe.");

        var data = _mapper.Map<TecnicoDetailDto>(actualizado);

        return Result<TecnicoDetailDto>.Success(
            data, 200, "OK",
            "Técnico actualizado correctamente.");
    }

    // DELETE
    public async Task<Result<int>> DeleteAsync(int id)
    {
        var tecnico = await _repository.GetByIdAsync(id);

        if (tecnico is null)
            return Result<int>.Failure(
                404, "Not Found", $"El técnico {id} no existe.");

        if (await _repository.TieneEspecialidadesAsync(id))
            return Result<int>.Failure(
                409, "Conflict",
                "No se puede eliminar un técnico con especialidades asociadas.");

        if (await _repository.TieneAsignacionesAsync(id))
            return Result<int>.Failure(
                409, "Conflict",
                "No se puede eliminar un técnico con órdenes asignadas.");

        if (!await _repository.DeleteAsync(id))
            return Result<int>.Failure(
                404, "Not Found", $"El técnico {id} no existe.");

        return Result<int>.Success(
            id, 200, "OK",
            "Técnico eliminado correctamente.");
    }

    // ASOCIAR ESPECIALIDAD
    public async Task<Result<TecnicoDetailDto>> AsociarEspecialidadAsync(
        int id, AsignarEspecialidadDto dto)
    {
        var tecnico = await _repository.GetByIdAsync(id);

        if (tecnico is null)
            return Result<TecnicoDetailDto>.Failure(
                404, "Not Found", $"El técnico {id} no existe.");

        if (!await _repository.EspecialidadExisteAsync(
            dto.IdEspecialidad))
            return Result<TecnicoDetailDto>.Failure(
                404, "Not Found",
                $"La especialidad {dto.IdEspecialidad} no existe.");

        if (await _repository.TieneEspecialidadAsync(
            id, dto.IdEspecialidad))
            return Result<TecnicoDetailDto>.Failure(
                409, "Conflict",
                "El técnico ya tiene esa especialidad.");

        if (string.IsNullOrWhiteSpace(dto.NivelCertificacion) ||
            dto.FechaDesde == default ||
            dto.FechaDesde.Date > DateTime.Today)
            return Result<TecnicoDetailDto>.Failure(
                400, "Bad Request",
                "La certificación y la fecha deben ser válidas.");

        await _repository.AsociarEspecialidadAsync(
            id,
            dto.IdEspecialidad,
            dto.NivelCertificacion.Trim(),
            dto.FechaDesde.Date);

        return await GetByIdAsync(id);
    }

    // DESASOCIAR ESPECIALIDAD
    public async Task<Result<TecnicoDetailDto>> DesasociarEspecialidadAsync(
        int id, int idEspecialidad)
    {
        var tecnico = await _repository.GetByIdAsync(id);

        if (tecnico is null)
            return Result<TecnicoDetailDto>.Failure(
                404, "Not Found", $"El técnico {id} no existe.");

        if (!await _repository.DesasociarEspecialidadAsync(
            id, idEspecialidad))
            return Result<TecnicoDetailDto>.Failure(
                404, "Not Found",
                "El técnico no tiene esa especialidad asociada.");

        return await GetByIdAsync(id);
    }
}