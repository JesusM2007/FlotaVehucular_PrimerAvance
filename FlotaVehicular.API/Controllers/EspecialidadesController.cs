using FlotaVehicular.API.Models;
using FlotaVehicular.Application.DTO;
using FlotaVehicular.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FlotaVehicular.API.Controllers;

[Route("api/especialidades")]
[ApiController]
[Produces("application/json")]
[ProducesResponseType<ApiErrorResponse>(400)]
[ProducesResponseType<ApiErrorResponse>(404)]
[ProducesResponseType<ApiErrorResponse>(409)]
[ProducesResponseType<ApiErrorResponse>(500)]
public class EspecialidadesController(IEspecialidadService service, ILogger<EspecialidadesController> logger) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Lista las especialidades con la cantidad de técnicos que las poseen.")]
    [ProducesResponseType<List<EspecialidadListDto>>(200)]
    public async Task<ActionResult<List<EspecialidadListDto>>> GetAll() => Ok(await service.GetAllAsync());

    [HttpGet("{id:int}", Name = "GetEspecialidadById")]
    [EndpointSummary("Consulta una especialidad con los técnicos que la poseen, su nivel y disponibilidad.")]
    [ProducesResponseType<EspecialidadDetailDto>(200)]
    public async Task<ActionResult<EspecialidadDetailDto>> GetById(int id) => Ok(await service.GetByIdAsync(id));

    [HttpPost]
    [EndpointSummary("Registra una especialidad con nombre único e identificador generado por SQL Server.")]
    [ProducesResponseType<EspecialidadDetailDto>(201)]
    public async Task<ActionResult<EspecialidadDetailDto>> Create(EspecialidadCreateDto dto)
    {
        var result = await service.AddAsync(dto);
        Log("creada", result.IdEspecialidad);
        return CreatedAtRoute("GetEspecialidadById", new { id = result.IdEspecialidad }, result);
    }

    [HttpPut("{id:int}")]
    [EndpointSummary("Actualiza los datos de una especialidad.")]
    [ProducesResponseType<EspecialidadDetailDto>(200)]
    public async Task<ActionResult<EspecialidadDetailDto>> Update(int id, EspecialidadUpdateDto dto)
    {
        var result = await service.UpdateAsync(id, dto);
        Log("actualizada", id);
        return Ok(result);
    }

    [HttpDelete("{id:int}")]
    [EndpointSummary("Elimina una especialidad que no tenga técnicos asociados.")]
    [ProducesResponseType(204)]
    public async Task<IActionResult> Delete(int id)
    {
        await service.DeleteAsync(id);
        Log("eliminada", id);
        return NoContent();
    }

    private void Log(string action, int id) => logger.LogInformation(
        "Especialidad {EspecialidadId}: {Action}. TraceId: {TraceId}", id, action, HttpContext.TraceIdentifier);
}
