using FlotaVehicular.Application.Interfaces;
using FlotaVehicular.Domain.DTO;
using FlotaVehicular.Domain.DTO.PatternResult;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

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
    /// <summary>
    /// Lista órdenes de mantenimiento y permite filtrar por vehículo.
    /// </summary>
    [HttpGet]
    [ProducesResponseType<Result<IEnumerable<OrdenMantenimientoListDto>>>(200)]
    [ProducesResponseType<Result<Dictionary<string, string[]>>>(400)]
    public async Task<IActionResult> GetAllAsync(
        [FromQuery, Range(1, int.MaxValue)] int? idVehiculo)
    {
        var result = await _service.GetAllAsync(idVehiculo);

        return StatusCode(result.Status, result);
    }

    // GET api/ordenes/1
    /// <summary>
    /// Obtiene el detalle de una orden por su identificador.
    /// </summary>
    [HttpGet("{id:int}", Name = "GetOrdenById")]
    [ProducesResponseType<Result<OrdenMantenimientoDetailDto>>(200)]
    [ProducesResponseType<Result<object>>(404)]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var result = await _service.GetByIdAsync(id);

        return StatusCode(result.Status, result);
    }

    // POST api/ordenes
    /// <summary>
    /// Registra órdenes de mantenimiento.
    /// </summary>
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
