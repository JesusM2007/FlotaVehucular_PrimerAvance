
using FlotaVehicular.Application.DTO;
using FlotaVehicular.Application.Interfaces;
using FlotaVehicular.Domain.DTO;
using FlotaVehicular.Domain.DTO.PatternResult;
using FlotaVehicular.Domain.Entities;
using FlotaVehicular.Infrastructure.Interfaces;
using MapsterMapper;

namespace FlotaVehicular.Application.Implementation;

public class CategoriaActivoService : ICategoriaActivoService
{
    private readonly ICategoriaActivoRepository _repository;
    private readonly IMapper _mapper;

    public CategoriaActivoService(
        ICategoriaActivoRepository repository,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    // GET ALL
    public async Task<Result<IEnumerable<CategoriaActivoListDto>>> GetAllAsync()
    {
        var categorias = await _repository.GetAllAsync();

        var data = _mapper.Map<IEnumerable<CategoriaActivoListDto>>(categorias);

        return Result<IEnumerable<CategoriaActivoListDto>>.Success(data);
    }

    // GET BY ID
    public async Task<Result<CategoriaActivoDetailDto>> GetByIdAsync(int id)
    {
        var categoria = await _repository.GetByIdAsync(id);

        if (categoria is null)
            return Result<CategoriaActivoDetailDto>.Failure(
                404, "Not Found", $"La categoría {id} no existe.");

        var data = _mapper.Map<CategoriaActivoDetailDto>(categoria);

        return Result<CategoriaActivoDetailDto>.Success(data);
    }

    // CREATE
    public async Task<Result<CategoriaActivoDetailDto>> AddAsync(
        CategoriaActivoCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre))
            return Result<CategoriaActivoDetailDto>.Failure(
                400, "Bad Request", "El nombre es obligatorio.");

        var nombre = dto.Nombre.Trim();

        if (await _repository.ExisteNombreAsync(nombre))
            return Result<CategoriaActivoDetailDto>.Failure(
                409, "Conflict",
                "Ya existe una categoría con ese nombre.");

        var entidad = _mapper.Map<CategoriaActivo>(dto);
        entidad.Nombre = nombre;

        var creada = await _repository.AddAsync(entidad);

        var data = _mapper.Map<CategoriaActivoDetailDto>(creada);

        return Result<CategoriaActivoDetailDto>.Success(
            data, 201, "Created", "Categoría registrada correctamente.");
    }

    // UPDATE
    public async Task<Result<CategoriaActivoDetailDto>> UpdateAsync(
        int id, CategoriaActivoUpdateDto dto)
    {
        var existente = await _repository.GetByIdAsync(id);

        if (existente is null)
            return Result<CategoriaActivoDetailDto>.Failure(
                404, "Not Found", $"La categoría {id} no existe.");

        if (string.IsNullOrWhiteSpace(dto.Nombre))
            return Result<CategoriaActivoDetailDto>.Failure(
                400, "Bad Request", "El nombre es obligatorio.");

        var nombre = dto.Nombre.Trim();

        if (await _repository.ExisteNombreAsync(nombre, id))
            return Result<CategoriaActivoDetailDto>.Failure(
                409, "Conflict",
                "Ya existe una categoría con ese nombre.");

        var entidad = _mapper.Map<CategoriaActivo>(dto);
        entidad.IdCategoria = id;
        entidad.Nombre = nombre;

        if (!await _repository.UpdateAsync(entidad))
            return Result<CategoriaActivoDetailDto>.Failure(
                404, "Not Found", $"La categoría {id} no existe.");

        var actualizada = await _repository.GetByIdAsync(id);

        if (actualizada is null)
            return Result<CategoriaActivoDetailDto>.Failure(
                404, "Not Found", $"La categoría {id} no existe.");

        var data = _mapper.Map<CategoriaActivoDetailDto>(actualizada);

        return Result<CategoriaActivoDetailDto>.Success(
            data, 200, "OK", "Categoría actualizada correctamente.");
    }

    // DELETE
    public async Task<Result<int>> DeleteAsync(int id)
    {
        var categoria = await _repository.GetByIdAsync(id);

        if (categoria is null)
            return Result<int>.Failure(
                404, "Not Found", $"La categoría {id} no existe.");

        if (await _repository.TieneVehiculosAsync(id))
            return Result<int>.Failure(
                409, "Conflict",
                "No se puede eliminar una categoría con vehículos asociados.");

        if (!await _repository.DeleteAsync(id))
            return Result<int>.Failure(
                404, "Not Found", $"La categoría {id} no existe.");

        return Result<int>.Success(
            id, 200, "OK", "Categoría eliminada correctamente.");
    }
}
