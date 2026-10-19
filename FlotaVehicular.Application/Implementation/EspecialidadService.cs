using FlotaVehicular.Application.DTO;
using FlotaVehicular.Application.Interfaces;
using FlotaVehicular.Application.Mapper;
using FlotaVehicular.Domain.DTO.PatternResult;
using FlotaVehicular.Domain.Entities;
using FlotaVehicular.Infrastructure.Interfaces;
using MapsterMapper;
using System.ComponentModel.DataAnnotations;

namespace FlotaVehicular.Application.Implementation;

public class EspecialidadService : IEspecialidadService
{
    private readonly IEspecialidadRepository _repository;
    private readonly IMapper _mapper;

    public EspecialidadService(
        IEspecialidadRepository repository,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    // GET ALL
    public async Task<Result<IEnumerable<EspecialidadListDto>>> GetAllAsync()
    {
        var especialidades = await _repository.GetAllAsync();

        var data = _mapper.Map<IEnumerable<EspecialidadListDto>>(
            especialidades);

        return Result<IEnumerable<EspecialidadListDto>>.Success(data);
    }

    // GET BY ID
    public async Task<Result<EspecialidadDetailDto>> GetByIdAsync(int id)
    {
        var especialidad = await _repository.GetByIdAsync(id);

        if (especialidad is null)
            return Result<EspecialidadDetailDto>.Failure(
                404, "Not Found", $"La especialidad {id} no existe.");

        var data = _mapper.Map<EspecialidadDetailDto>(especialidad);

        return Result<EspecialidadDetailDto>.Success(data);
    }

    // CREATE
    public async Task<Result<EspecialidadDetailDto>> AddAsync(
        EspecialidadCreateDto dto)
    {
        var nombre = dto.Nombre.Trim();

        if (string.IsNullOrWhiteSpace(nombre))
            return Result<EspecialidadDetailDto>.Failure(
                400, "Bad Request", "El nombre es obligatorio.");

        if (await _repository.ExisteNombreAsync(nombre))
            return Result<EspecialidadDetailDto>.Failure(
                409, "Conflict",
                "Ya existe una especialidad con ese nombre.");

        var entidad = _mapper.Map<Especialidad>(dto);
        entidad.Nombre = nombre;

        var creada = await _repository.AddAsync(entidad);

        var data = _mapper.Map<EspecialidadDetailDto>(creada);

        return Result<EspecialidadDetailDto>.Success(
            data, 201, "Created",
            "Especialidad registrada correctamente.");
    }

    // UPDATE
    public async Task<Result<EspecialidadDetailDto>> UpdateAsync(
        int id, EspecialidadUpdateDto dto)
    {
        var existente = await _repository.GetByIdAsync(id);

        if (existente is null)
            return Result<EspecialidadDetailDto>.Failure(
                404, "Not Found", $"La especialidad {id} no existe.");

        var nombre = dto.Nombre.Trim();

        if (string.IsNullOrWhiteSpace(nombre))
            return Result<EspecialidadDetailDto>.Failure(
                400, "Bad Request", "El nombre es obligatorio.");

        if (await _repository.ExisteNombreAsync(nombre, id))
            return Result<EspecialidadDetailDto>.Failure(
                409, "Conflict",
                "Ya existe una especialidad con ese nombre.");

        var entidad = _mapper.Map<Especialidad>(dto);
        entidad.IdEspecialidad = id;
        entidad.Nombre = nombre;

        if (!await _repository.UpdateAsync(entidad))
            return Result<EspecialidadDetailDto>.Failure(
                404, "Not Found", $"La especialidad {id} no existe.");

        var actualizada = await _repository.GetByIdAsync(id);

        if (actualizada is null)
            return Result<EspecialidadDetailDto>.Failure(
                404, "Not Found", $"La especialidad {id} no existe.");

        var data = _mapper.Map<EspecialidadDetailDto>(actualizada);

        return Result<EspecialidadDetailDto>.Success(
            data, 200, "OK",
            "Especialidad actualizada correctamente.");
    }

    // DELETE
    public async Task<Result<int>> DeleteAsync(int id)
    {
        var especialidad = await _repository.GetByIdAsync(id);

        if (especialidad is null)
            return Result<int>.Failure(
                404, "Not Found", $"La especialidad {id} no existe.");

        if (await _repository.TieneTecnicosAsync(id))
            return Result<int>.Failure(
                409, "Conflict",
                "No se puede eliminar una especialidad con técnicos asociados.");

        if (!await _repository.DeleteAsync(id))
            return Result<int>.Failure(
                404, "Not Found", $"La especialidad {id} no existe.");

        return Result<int>.Success(
            id, 200, "OK",
            "Especialidad eliminada correctamente.");
    }
}
