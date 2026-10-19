using FlotaVehicular.Application.DTO;
using FlotaVehicular.Application.Interfaces;
using FlotaVehicular.Domain.DTO.PatternResult;
using Microsoft.AspNetCore.Mvc;

namespace FlotaVehicular.API.Controllers;

[ApiController]
[Route("api/especialidades")]
public class EspecialidadesController : ControllerBase
{
    private readonly IEspecialidadService _service;

    public EspecialidadesController(IEspecialidadService service)
    {
        _service = service;
    }

    // GET: api/especialidades
    [HttpGet]
    public async Task<IActionResult> GetAllAsync()
    {
        var result = await _service.GetAllAsync();

        return StatusCode(result.Status, result);
    }

    // GET: api/especialidades/1
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var result = await _service.GetByIdAsync(id);

        return StatusCode(result.Status, result);
    }

    // POST: api/especialidades
    [HttpPost]
    public async Task<IActionResult> AddAsync(
        [FromBody] EspecialidadCreateDto dto)
    {
        var result = await _service.AddAsync(dto);

        return StatusCode(result.Status, result);
    }

    // PUT: api/especialidades/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAsync(
        int id, [FromBody] EspecialidadUpdateDto dto)
    {
        var result = await _service.UpdateAsync(id, dto);

        return StatusCode(result.Status, result);
    }

    // DELETE: api/especialidades/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var result = await _service.DeleteAsync(id);

        return StatusCode(result.Status, result);
    }
}