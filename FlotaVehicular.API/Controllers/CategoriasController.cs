using FlotaVehicular.API.Models;
using FlotaVehicular.Application.DTO;
using FlotaVehicular.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FlotaVehicular.API.Controllers;

[ApiController]
[Route("api/categorias")]
[Produces("application/json")]
[ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
[ProducesResponseType<ApiErrorResponse>(StatusCodes.Status500InternalServerError)]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaActivoService _service;
    private readonly ILogger<CategoriasController> _logger;

    public CategoriasController(ICategoriaActivoService service, ILogger<CategoriasController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpGet]
    [EndpointSummary("Lista las categorías con la cantidad de vehículos asociados.")]
    [ProducesResponseType<List<CategoriaActivoListDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<CategoriaActivoListDto>>> GetAll() =>
        Ok(await _service.GetAllAsync());

    [HttpGet("{id:int}", Name = "GetCategoriaById")]
    [EndpointSummary("Consulta una categoría con sus parámetros y el resumen de vehículos.")]
    [ProducesResponseType<CategoriaActivoDetailDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoriaActivoDetailDto>> GetById(int id) =>
        Ok(await _service.GetByIdAsync(id));

    [HttpPost]
    [EndpointSummary("Registra una categoría con nombre único e identificador automático.")]
    [ProducesResponseType<CategoriaActivoDetailDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CategoriaActivoDetailDto>> Create(CategoriaActivoCreateDto dto)
    {
        var creada = await _service.AddAsync(dto);
        _logger.LogInformation("Categoría {CategoriaId} creada. TraceId: {TraceId}",
            creada.IdCategoria, HttpContext.TraceIdentifier);
        return CreatedAtRoute("GetCategoriaById", new { id = creada.IdCategoria }, creada);
    }

    [HttpPut("{id:int}")]
    [EndpointSummary("Actualiza los datos de una categoría sin modificar sus vehículos.")]
    [ProducesResponseType<CategoriaActivoDetailDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CategoriaActivoDetailDto>> Update(int id, CategoriaActivoUpdateDto dto)
    {
        var actualizada = await _service.UpdateAsync(id, dto);
        _logger.LogInformation("Categoría {CategoriaId} actualizada. TraceId: {TraceId}",
            id, HttpContext.TraceIdentifier);
        return Ok(actualizada);
    }

    [HttpDelete("{id:int}")]
    [EndpointSummary("Elimina una categoría únicamente cuando no tiene vehículos asociados.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        _logger.LogInformation("Categoría {CategoriaId} eliminada. TraceId: {TraceId}",
            id, HttpContext.TraceIdentifier);
        return NoContent();
    }
}
