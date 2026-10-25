using FlotaVehicular.Application.Interfaces;
using FlotaVehicular.Domain.DTO;
using FlotaVehicular.Domain.DTO.PatternResult;
using Microsoft.AspNetCore.Mvc;

namespace FlotaVehicular.API.Controllers;

[ApiController]
[Route("api/tecnicos")]
[Produces("application/json")]
[ProducesResponseType<Result<object>>(500)]
public class TecnicoController : ControllerBase
{
    private readonly ITecnicoService _service;

    public TecnicoController(ITecnicoService service)
    {
        _service = service;
    }

    // GET ALL
    /// <summary>
    /// Lista técnicos.
    /// </summary>
    [HttpGet]
    [ProducesResponseType<Result<IEnumerable<TecnicoListDto>>>(200)]
    [ProducesResponseType<Result<Dictionary<string, string[]>>>(400)]
    public async Task<IActionResult> GetAllAsync(
        [FromQuery] TecnicoFiltroDto filtro)
    {
        var result = await _service.GetAllAsync(filtro);

        return StatusCode(result.Status, result);
    }

    // GET BY ID
    /// <summary>
    /// Obtiene el detalle de un técnico por su identificador.
    /// </summary>
    [HttpGet("{id:int}", Name = "GetTecnicoById")]
    [ProducesResponseType<Result<TecnicoDetailDto>>(200)]
    [ProducesResponseType<Result<object>>(404)]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var result = await _service.GetByIdAsync(id);

        return StatusCode(result.Status, result);
    }

    // POST
    /// <summary>
    /// Registra técnicos.
    /// </summary>
    [HttpPost]
    [ProducesResponseType<Result<TecnicoDetailDto>>(201)]
    [ProducesResponseType<Result<Dictionary<string, string[]>>>(400)]
    [ProducesResponseType<Result<object>>(409)]
    public async Task<IActionResult> AddAsync(
        [FromBody] TecnicoCreateDto dto)
    {
        var result = await _service.AddAsync(dto);

        if (!result.IsSuccess)
            return StatusCode(result.Status, result);

        return CreatedAtRoute(
            "GetTecnicoById",
            new { id = result.Data!.IdTecnico },
            result);
    }

    // PUT
    /// <summary>
    /// Actualiza técnicos.
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType<Result<TecnicoDetailDto>>(200)]
    [ProducesResponseType<Result<Dictionary<string, string[]>>>(400)]
    [ProducesResponseType<Result<object>>(404)]
    [ProducesResponseType<Result<object>>(409)]
    public async Task<IActionResult> UpdateAsync(
        int id, [FromBody] TecnicoUpdateDto dto)
    {
        var result = await _service.UpdateAsync(id, dto);

        return StatusCode(result.Status, result);
    }

    // DELETE
    /// <summary>
    /// Elimina técnicos.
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

    // ASOCIAR ESPECIALIDAD
    /// <summary>
    /// Asocia una especialidad al técnico con nivel y fecha de certificación.
    /// </summary>
    [HttpPost("{id:int}/especialidades")]
    [ProducesResponseType<Result<TecnicoDetailDto>>(200)]
    [ProducesResponseType<Result<Dictionary<string, string[]>>>(400)]
    [ProducesResponseType<Result<object>>(404)]
    [ProducesResponseType<Result<object>>(409)]
    public async Task<IActionResult> AsociarEspecialidadAsync(
        int id, [FromBody] AsignarEspecialidadDto dto)
    {
        var result = await _service.AsociarEspecialidadAsync(
            id, dto);

        return StatusCode(result.Status, result);
    }

    // DESASOCIAR ESPECIALIDAD
    /// <summary>
    /// Desasocia una especialidad del técnico.
    /// </summary>
    [HttpDelete("{id:int}/especialidades/{idEspecialidad:int}")]
    [ProducesResponseType<Result<TecnicoDetailDto>>(200)]
    [ProducesResponseType<Result<object>>(404)]
    public async Task<IActionResult> DesasociarEspecialidadAsync(
        int id, int idEspecialidad)
    {
        var result = await _service.DesasociarEspecialidadAsync(
            id, idEspecialidad);

        return StatusCode(result.Status, result);
    }
}
