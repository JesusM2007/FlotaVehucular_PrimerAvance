using FlotaVehicular.API.Models;
using FlotaVehicular.Application.DTO;
using FlotaVehicular.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FlotaVehicular.API.Controllers;

[ApiController]
[Route("api/tecnicos")]
public class TecnicoController : ControllerBase
{
    private readonly ITecnicoService _service;

    public TecnicoController(ITecnicoService service)
    {
        _service = service;
    }

    // GET ALL
    [HttpGet]
    public async Task<IActionResult> GetAllAsync(
        [FromQuery] TecnicoFiltroDto filtro)
    {
        var result = await _service.GetAllAsync(filtro);

        return StatusCode(result.Status, result);
    }

    // GET BY ID
    [HttpGet("{id:int}", Name = "GetTecnicoById")]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var result = await _service.GetByIdAsync(id);

        return StatusCode(result.Status, result);
    }

    // POST
    [HttpPost]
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
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAsync(
        int id, [FromBody] TecnicoUpdateDto dto)
    {
        var result = await _service.UpdateAsync(id, dto);

        return StatusCode(result.Status, result);
    }

    // DELETE
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var result = await _service.DeleteAsync(id);

        return StatusCode(result.Status, result);
    }

    // ASOCIAR ESPECIALIDAD
    [HttpPost("{id:int}/especialidades")]
    public async Task<IActionResult> AsociarEspecialidadAsync(
        int id, [FromBody] AsignarEspecialidadDto dto)
    {
        var result = await _service.AsociarEspecialidadAsync(
            id, dto);

        return StatusCode(result.Status, result);
    }

    // DESASOCIAR ESPECIALIDAD
    [HttpDelete("{id:int}/especialidades/{idEspecialidad:int}")]
    public async Task<IActionResult> DesasociarEspecialidadAsync(
        int id, int idEspecialidad)
    {
        var result = await _service.DesasociarEspecialidadAsync(
            id, idEspecialidad);

        return StatusCode(result.Status, result);
    }
}