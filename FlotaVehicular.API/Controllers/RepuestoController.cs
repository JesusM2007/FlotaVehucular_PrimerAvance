using FlotaVehicular.Application.Interfaces;
using FlotaVehicular.Domain.DTO;
using FlotaVehicular.Domain.DTO.PatternResult;
using FlotaVehicular.Domain.Entities;

using Microsoft.AspNetCore.Mvc;

namespace FlotaVehicular.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[ProducesResponseType<Result<object>>(500)]
public class RepuestoController : ControllerBase
    {
        private readonly IRepuestoService _service;

        public RepuestoController(IRepuestoService service)
        {
            _service = service;
        }

        // GET ALL
    /// <summary>
    /// Lista repuestos.
    /// </summary>
    [HttpGet]
    [ProducesResponseType<Result<IEnumerable<RepuestoListDto>>>(200)]
    [ProducesResponseType<Result<Dictionary<string, string[]>>>(400)]
    public async Task<IActionResult> GetAllAsync(
            [FromQuery] bool soloStockBajo = false)
        {
            var result = await _service.GetAllAsync(soloStockBajo);

            return StatusCode(result.Status, result);
        }

        // GET BY ID
    /// <summary>
    /// Obtiene el detalle de un repuesto por su identificador.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<Result<RepuestoDetailDto>>(200)]
    [ProducesResponseType<Result<object>>(404)]
    public async Task<IActionResult> GetByIdAsync(int id)
        {
            var result = await _service.GetByIdAsync(id);

            return StatusCode(result.Status, result);
        }

        // CREATE
    /// <summary>
    /// Registra repuestos.
    /// </summary>
    [HttpPost]
    [ProducesResponseType<Result<RepuestoDetailDto>>(201)]
    [ProducesResponseType<Result<Dictionary<string, string[]>>>(400)]
    [ProducesResponseType<Result<object>>(409)]

    public async Task<IActionResult> AddAsync(
            [FromBody] RepuestoDto dto)
        {
            var result = await _service.AddAsync(dto);

            return StatusCode(result.Status, result);
        }

        // UPDATE
    /// <summary>
    /// Actualiza repuestos.
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType<Result<RepuestoDetailDto>>(200)]
    [ProducesResponseType<Result<Dictionary<string, string[]>>>(400)]
    [ProducesResponseType<Result<object>>(404)]
    [ProducesResponseType<Result<object>>(409)]
    public async Task<IActionResult> UpdateAsync(
            int id, [FromBody] RepuestoUpdateDto dto)
        {
            var result = await _service.UpdateAsync(id, dto);

            return StatusCode(result.Status, result);
        }

        // DELETE
    /// <summary>
    /// Elimina repuestos.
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
