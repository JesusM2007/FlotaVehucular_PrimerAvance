using FlotaVehicular.Application.Interfaces;
using FlotaVehicular.Domain.DTO;
using FlotaVehicular.Domain.DTO.PatternResult;
using Microsoft.AspNetCore.Mvc;

namespace FlotaVehicular.API.Controllers;
[ApiController]
[Route("api/ordenes")]
[Produces("application/json")]
[ProducesResponseType<Result<object>>(500)]
public class OrdenMantenimientoController : ControllerBase
{
    private readonly IOrdenMantenimientoService _service;

    public OrdenMantenimientoController(
        IOrdenMantenimientoService service)
    {
        _service = service;
    }

    // GET api/ordenes
    [HttpGet]
    [ProducesResponseType<Result<IEnumerable<OrdenMantenimientoListDto>>>(200)]
    public async Task<IActionResult> GetAllAsync()
    {
        var result = await _service.GetAllAsync();

        return StatusCode(result.Status, result);
    }

    // GET api/ordenes/1
    [HttpGet("{id:int}", Name = "GetOrdenById")]
    [ProducesResponseType<Result<OrdenMantenimientoDetailDto>>(200)]
    [ProducesResponseType<Result<object>>(404)]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var result = await _service.GetByIdAsync(id);

        return StatusCode(result.Status, result);
    }

    // POST api/ordenes
    [HttpPost]
    [ProducesResponseType<Result<OrdenMantenimientoDetailDto>>(201)]
    [ProducesResponseType<Result<Dictionary<string, string[]>>>(400)]
    [ProducesResponseType<Result<object>>(404)]
    [ProducesResponseType<Result<object>>(409)]
    public async Task<IActionResult> AddAsync(
        [FromBody] OrdenMantenimientoDto dto)
    {
        var result = await _service.AddAsync(dto);

        if (!result.IsSuccess)
        {
            return StatusCode(result.Status, result);
        }

        return CreatedAtRoute(
            "GetOrdenById",
            new { id = result.Data!.IdOrden },
            result);
    }
}