using FlotaVehicular.Application.Interfaces;
using FlotaVehicular.Domain.Entities;
using FlotaVehicular.Domain.Exceptions;
using FlotaVehicular.Infrastructure.Interfaces;

namespace FlotaVehicular.Application.Implementation;

public class CategoriaActivoService : ICategoriaActivoService
{
    private readonly ICategoriaActivoRepository _repository;

    public CategoriaActivoService(ICategoriaActivoRepository repository)
    {
        _repository = repository;
    }

    public Task<List<CategoriaActivo>> GetAllAsync() => _repository.GetAllAsync();

    public async Task<CategoriaActivo> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException($"La categoría {id} no existe.");
    }

    public async Task<CategoriaActivo> AddAsync(CategoriaActivo categoria)
    {
        ValidarDatos(categoria);
        if (await _repository.ExisteNombreAsync(categoria.Nombre))
            throw new ConflictException("Ya existe una categoría con ese nombre.");

        return await _repository.AddAsync(categoria);
    }

    public async Task<bool> UpdateAsync(CategoriaActivo categoria)
    {
        var existente = await GetByIdAsync(categoria.IdCategoria);
        ValidarDatos(categoria);
        if (await _repository.ExisteNombreAsync(categoria.Nombre, categoria.IdCategoria))
            throw new ConflictException("Ya existe una categoría con ese nombre.");

        // Solo se modifican los datos de la categoría, nunca sus vehículos.
        existente.Nombre = categoria.Nombre;
        existente.Descripcion = categoria.Descripcion;
        existente.IntervaloKm = categoria.IntervaloKm;
        existente.IntervaloDias = categoria.IntervaloDias;
        return await _repository.UpdateAsync(existente);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await GetByIdAsync(id);
        if (await _repository.TieneVehiculosAsync(id))
            throw new ConflictException("No se puede eliminar una categoría con vehículos asociados.");

        if (!await _repository.DeleteAsync(id))
            throw new NotFoundException($"La categoría {id} no existe.");
        return true;
    }

    private static void ValidarDatos(CategoriaActivo categoria)
    {
        if (string.IsNullOrWhiteSpace(categoria.Nombre))
            throw new BusinessValidationException("El nombre de la categoría es obligatorio.");

        categoria.Nombre = categoria.Nombre.Trim();
        categoria.Descripcion = categoria.Descripcion?.Trim();
        if (categoria.Nombre.Length > 80)
            throw new BusinessValidationException("El nombre no puede superar 80 caracteres.");
        if (categoria.Descripcion?.Length > 250)
            throw new BusinessValidationException("La descripción no puede superar 250 caracteres.");
        if (categoria.IntervaloKm <= 0 || categoria.IntervaloDias <= 0)
            throw new BusinessValidationException("Los intervalos de kilometraje y días deben ser mayores a cero.");
    }
}
