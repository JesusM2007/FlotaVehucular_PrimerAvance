using FlotaVehicular.API.Models;
using FlotaVehicular.Application.DTO;
using FlotaVehicular.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FlotaVehicular.API.Controllers;

[Route("api/tecnicos")]
[ApiController]
[Produces("application/json")]
[ProducesResponseType<ApiErrorResponse>(400)]
[ProducesResponseType<ApiErrorResponse>(404)]
[ProducesResponseType<ApiErrorResponse>(409)]
[ProducesResponseType<ApiErrorResponse>(500)]
public class TecnicoController(ITecnicoService service, ILogger<TecnicoController> logger) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Lista técnicos con filtro por disponibilidad y especialidad, e incluye la cantidad de especialidades.")]
    [ProducesResponseType<List<TecnicoListDto>>(200)]
    public async Task<ActionResult<List<TecnicoListDto>>> GetAll([FromQuery] TecnicoFiltroDto filtro) =>
        Ok(await service.GetAllAsync(filtro));

    [HttpGet("{id:int}", Name = "GetTecnicoById")]
    [EndpointSummary("Consulta un técnico con su contacto y el detalle de sus especialidades con antigüedad.")]
    [ProducesResponseType<TecnicoDetailDto>(200)]
    public async Task<ActionResult<TecnicoDetailDto>> GetById(int id) => Ok(await service.GetByIdAsync(id));

    [HttpPost]
    [EndpointSummary("Registra un técnico con identificación única e identificador generado por SQL Server.")]
    [ProducesResponseType<TecnicoDetailDto>(201)]
    public async Task<ActionResult<TecnicoDetailDto>> Create(TecnicoCreateDto dto)
    {
        var result = await service.AddAsync(dto);
        Log("creado", result.IdTecnico);
        return CreatedAtRoute("GetTecnicoById", new { id = result.IdTecnico }, result);
    }

    [HttpPut("{id:int}")]
    [EndpointSummary("Actualiza los datos de un técnico sin modificar sus especialidades.")]
    [ProducesResponseType<TecnicoDetailDto>(200)]
    public async Task<ActionResult<TecnicoDetailDto>> Update(int id, TecnicoUpdateDto dto)
    {
        var result = await service.UpdateAsync(id, dto);
        Log("actualizado", id);
        return Ok(result);
    }

    [HttpDelete("{id:int}")]
    [EndpointSummary("Elimina un técnico sin especialidades ni órdenes asignadas.")]
    [ProducesResponseType(204)]
    public async Task<IActionResult> Delete(int id)
    {
        await service.DeleteAsync(id);
        Log("eliminado", id);
        return NoContent();
    }

    [HttpPost("{id:int}/especialidades")]
    [EndpointSummary("Asocia una especialidad al técnico con nivel de certificación y fecha desde la que la posee.")]
    [ProducesResponseType<TecnicoDetailDto>(200)]
    public async Task<ActionResult<TecnicoDetailDto>> AsociarEspecialidad(int id, AsignarEspecialidadDto dto)
    {
        var result = await service.AsociarEspecialidadAsync(id, dto);
        Log("especialidad asociada", id);
        return Ok(result);
    }

    [HttpDelete("{id:int}/especialidades/{idEspecialidad:int}")]
    [EndpointSummary("Desasocia una especialidad del técnico.")]
    [ProducesResponseType<TecnicoDetailDto>(200)]
    public async Task<ActionResult<TecnicoDetailDto>> DesasociarEspecialidad(int id, int idEspecialidad)
    {
        var result = await service.DesasociarEspecialidadAsync(id, idEspecialidad);
        Log("especialidad desasociada", id);
        return Ok(result);
    }

    private void Log(string action, int id) => logger.LogInformation(
        "Técnico {TecnicoId}: {Action}. TraceId: {TraceId}", id, action, HttpContext.TraceIdentifier);
}
