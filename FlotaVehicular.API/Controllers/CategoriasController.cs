using FlotaVehicular.Domain.DTO;
using FlotaVehicular.Application.Interfaces;
using FlotaVehicular.Domain.DTO.PatternResult;
using Microsoft.AspNetCore.Mvc;

namespace FlotaVehicular.API.Controllers;

    /// <summary>
    /// Gestión de categorías de activos.
    /// </summary>
[ApiController]
[Route("api/categorias")]
[Produces("application/json")]
[ProducesResponseType<Result<object>>(500)]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaActivoService _service;

    public CategoriasController(ICategoriaActivoService service)
    {
        _service = service;
    }

    /// <summary>
    /// Lista todas las categorías.
    /// </summary>
    /// <response code="200">Lista de categorías.</response>
    [HttpGet]
    [ProducesResponseType<Result<IEnumerable<CategoriaActivoListDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllAsync()
    {
        var result = await _service.GetAllAsync();

        return StatusCode(result.Status, result);
    }

    // GET api/categorias/1
    /// <summary>
    /// Obtiene el detalle de una categoría por su identificador.
    /// </summary>
    [HttpGet("{id:int}", Name = "GetCategoriaById")]
    [ProducesResponseType<Result<Dictionary<string, string[]>>>(400)]
    [ProducesResponseType<Result<CategoriaActivoDetailDto>>(200)]
    [ProducesResponseType<Result<object>>(404)]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var result = await _service.GetByIdAsync(id);

        return StatusCode(result.Status, result);
    }

    // POST api/categorias
    /// <summary>
    /// Registra categorías.
    /// </summary>
    [HttpPost]
    [ProducesResponseType<Result<CategoriaActivoDetailDto>>(201)]
    [ProducesResponseType<Result<Dictionary<string, string[]>>>(400)]
    [ProducesResponseType<Result<object>>(409)]
    public async Task<IActionResult> AddAsync(
        [FromBody] CategoriaActivoCreateDto dto)
    {
        var result = await _service.AddAsync(dto);

        if (!result.IsSuccess)
            return StatusCode(result.Status, result);

        return CreatedAtRoute(
            "GetCategoriaById",
            new { id = result.Data!.IdCategoria },
            result);
    }

    // PUT api/categorias/1
    /// <summary>
    /// Actualiza categorías.
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType<Result<Dictionary<string, string[]>>>(400)]
    [ProducesResponseType<Result<CategoriaActivoDetailDto>>(200)]
    [ProducesResponseType<Result<object>>(404)]
    [ProducesResponseType<Result<object>>(409)]
    public async Task<IActionResult> UpdateAsync(
        int id, [FromBody] CategoriaActivoUpdateDto dto)
    {
        var result = await _service.UpdateAsync(id, dto);

        return StatusCode(result.Status, result);
    }

    // DELETE api/categorias/1
    /// <summary>
    /// Elimina categorías.
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType<Result<int>>(200)]
    [ProducesResponseType<Result<object>>(404)]
    [ProducesResponseType<Result<object>>(409)]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var result = await _service.DeleteAsync(id);

        return StatusCode(result.Status, result);
    }
}
