using FlotaVehicular.Domain.DTO;
using FlotaVehicular.Application.Interfaces;
using FlotaVehicular.Domain.DTO.PatternResult;
using Microsoft.AspNetCore.Mvc;

namespace FlotaVehicular.API.Controllers;

[ApiController]
[Route("api/especialidades")]
[Produces("application/json")]
[ProducesResponseType<Result<object>>(500)]
public class EspecialidadesController : ControllerBase
{
    private readonly IEspecialidadService _service;

    public EspecialidadesController(IEspecialidadService service)
    {
        _service = service;
    }

    // GET: api/especialidades
    /// <summary>
    /// Lista especialidades.
    /// </summary>
    [HttpGet]
    [ProducesResponseType<Result<IEnumerable<EspecialidadListDto>>>(200)]
    public async Task<IActionResult> GetAllAsync()
    {
        var result = await _service.GetAllAsync();

        return StatusCode(result.Status, result);
    }

    // GET: api/especialidades/1
    /// <summary>
    /// Obtiene el detalle de una especialidad por su identificador.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<Result<EspecialidadDetailDto>>(200)]
    [ProducesResponseType<Result<object>>(404)]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var result = await _service.GetByIdAsync(id);

        return StatusCode(result.Status, result);
    }

    // POST: api/especialidades
    /// <summary>
    /// Registra especialidades.
    /// </summary>
    [HttpPost]
    [ProducesResponseType<Result<EspecialidadDetailDto>>(201)]
    [ProducesResponseType<Result<Dictionary<string, string[]>>>(400)]
    [ProducesResponseType<Result<object>>(409)]
    public async Task<IActionResult> AddAsync(
        [FromBody] EspecialidadCreateDto dto)
    {
        var result = await _service.AddAsync(dto);

        return StatusCode(result.Status, result);
    }

    // PUT: api/especialidades/1
    /// <summary>
    /// Actualiza especialidades.
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType<Result<EspecialidadDetailDto>>(200)]
    [ProducesResponseType<Result<Dictionary<string, string[]>>>(400)]
    [ProducesResponseType<Result<object>>(404)]
    [ProducesResponseType<Result<object>>(409)]
    public async Task<IActionResult> UpdateAsync(
        int id, [FromBody] EspecialidadUpdateDto dto)
    {
        var result = await _service.UpdateAsync(id, dto);

        return StatusCode(result.Status, result);
    }

    // DELETE: api/especialidades/1
    /// <summary>
    /// Elimina especialidades.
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
