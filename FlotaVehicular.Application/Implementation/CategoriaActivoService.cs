using System.ComponentModel.DataAnnotations;
using FlotaVehicular.Application.DTO;
using FlotaVehicular.Application.Interfaces;
using FlotaVehicular.Application.Mapper;
using FlotaVehicular.Domain.Exceptions;
using FlotaVehicular.Domain.Queries;
using FlotaVehicular.Infrastructure.Interfaces;

namespace FlotaVehicular.Application.Implementation;

public class CategoriaActivoService : ICategoriaActivoService
{
    private readonly ICategoriaActivoRepository _repository;

    public CategoriaActivoService(ICategoriaActivoRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<CategoriaActivoListDto>> GetAllAsync() =>
        (await _repository.GetAllAsync()).Select(CategoriaActivoMapper.ToListDto).ToList();

    public async Task<CategoriaActivoDetailDto> GetByIdAsync(int id) =>
        CategoriaActivoMapper.ToDetailDto(await ObtenerAsync(id));

    public async Task<CategoriaActivoDetailDto> AddAsync(CategoriaActivoCreateDto dto)
    {
        ValidarDatos(dto);
        var categoria = CategoriaActivoMapper.ToEntity(dto);
        if (await _repository.ExisteNombreAsync(categoria.Nombre))
            throw new ConflictException("Ya existe una categoría con ese nombre.");

        var creada = await _repository.AddAsync(categoria);
        return CategoriaActivoMapper.ToDetailDto(new CategoriaActivoConsulta { Categoria = creada });
    }

    public async Task<CategoriaActivoDetailDto> UpdateAsync(int id, CategoriaActivoUpdateDto dto)
    {
        var consulta = await ObtenerAsync(id);
        ValidarDatos(dto);
        var datos = CategoriaActivoMapper.ToEntity(dto);
        if (await _repository.ExisteNombreAsync(datos.Nombre, id))
            throw new ConflictException("Ya existe una categoría con ese nombre.");

        var existente = consulta.Categoria;
        existente.Nombre = datos.Nombre;
        existente.Descripcion = datos.Descripcion;
        existente.IntervaloKm = datos.IntervaloKm;
        existente.IntervaloDias = datos.IntervaloDias;
        await _repository.UpdateAsync(existente);
        return CategoriaActivoMapper.ToDetailDto(consulta);
    }

    public async Task DeleteAsync(int id)
    {
        await ObtenerAsync(id);
        if (await _repository.TieneVehiculosAsync(id))
            throw new ConflictException("No se puede eliminar una categoría con vehículos asociados.");
        if (!await _repository.DeleteAsync(id))
            throw new NotFoundException($"La categoría {id} no existe.");
    }

    private async Task<CategoriaActivoConsulta> ObtenerAsync(int id) =>
        await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException($"La categoría {id} no existe.");

    private static void ValidarDatos(CategoriaActivoCreateDto dto)
    {
        // Reutiliza las reglas del contrato si el servicio se invoca fuera de MVC.
        var errores = new List<ValidationResult>();
        if (!Validator.TryValidateObject(dto, new ValidationContext(dto), errores, true))
            throw new BusinessValidationException(string.Join(" ", errores.Select(e => e.ErrorMessage)));
    }
}
