
using FlotaVehicular.Application.DTO;
using FlotaVehicular.Application.Interfaces;
using FlotaVehicular.Domain.DTO;
using FlotaVehicular.Domain.DTO.PatternResult;
using Microsoft.AspNetCore.Mvc;

namespace FlotaVehicular.API.Controllers;

[ApiController]
[Route("api/categorias")]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaActivoService _service;

    public CategoriasController(ICategoriaActivoService service)
    {
        _service = service;
    }

    // GET api/categorias
    [HttpGet]
    [ProducesResponseType<Result<IEnumerable<CategoriaActivoListDto>>>(200)]
    public async Task<IActionResult> GetAllAsync()
    {
        var result = await _service.GetAllAsync();

        return StatusCode(result.Status, result);
    }

    // GET api/categorias/1
    [HttpGet("{id:int}", Name = "GetCategoriaById")]
    [ProducesResponseType<Result<CategoriaActivoDetailDto>>(200)]
    [ProducesResponseType<Result<object>>(404)]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var result = await _service.GetByIdAsync(id);

        return StatusCode(result.Status, result);
    }

    // POST api/categorias
    [HttpPost]
    [ProducesResponseType<Result<CategoriaActivoDetailDto>>(201)]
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
    [HttpPut("{id:int}")]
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
