using FlotaVehicular.API.Models;
using FlotaVehicular.Application.DTO;
using FlotaVehicular.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FlotaVehicular.API.Controllers;

[Route("api/vehiculos")]
[ApiController]
[Produces("application/json")]
[ProducesResponseType<ApiErrorResponse>(400)]
[ProducesResponseType<ApiErrorResponse>(404)]
[ProducesResponseType<ApiErrorResponse>(409)]
[ProducesResponseType<ApiErrorResponse>(500)]
public class VehiculoController(IVehiculoService service, ILogger<VehiculoController> logger) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Lista vehículos con filtros por categoría y estado, antigüedad y cantidad de órdenes.")]
    [ProducesResponseType<List<VehiculoListDto>>(200)]
    public async Task<ActionResult<List<VehiculoListDto>>> GetAll([FromQuery] VehiculoFiltroDto filtro) =>
        Ok(await service.GetAllAsync(filtro));

    [HttpGet("{id:int}", Name = "GetVehiculoById")]
    [EndpointSummary("Consulta un vehículo con su categoría, parámetros de mantenimiento y órdenes.")]
    [ProducesResponseType<VehiculoDetailDto>(200)]
    public async Task<ActionResult<VehiculoDetailDto>> GetById(int id) => Ok(await service.GetByIdAsync(id));

    [HttpPost]
    [EndpointSummary("Registra un vehículo en estado Operativo con código y placa únicos.")]
    [ProducesResponseType<VehiculoDetailDto>(201)]
    public async Task<ActionResult<VehiculoDetailDto>> Create(VehiculoCreateDto dto)
    {
        var result = await service.AddAsync(dto);
        Log("creado", result.IdVehiculo);
        return CreatedAtRoute("GetVehiculoById", new { id = result.IdVehiculo }, result);
    }

    [HttpPut("{id:int}")]
    [EndpointSummary("Actualiza los datos del vehículo sin cambiar estado, imagen ni relaciones de órdenes.")]
    [ProducesResponseType<VehiculoDetailDto>(200)]
    public async Task<ActionResult<VehiculoDetailDto>> Update(int id, VehiculoUpdateDto dto)
    {
        var result = await service.UpdateAsync(id, dto);
        Log("actualizado", id);
        return Ok(result);
    }

    [HttpDelete("{id:int}")]
    [EndpointSummary("Da de baja lógica un vehículo sin órdenes asociadas, conservando el registro.")]
    [ProducesResponseType(204)]
    public async Task<IActionResult> Delete(int id)
    {
        await service.DeleteAsync(id);
        Log("dado de baja", id);
        return NoContent();
    }

    [HttpPatch("{id:int}/estado")]
    [EndpointSummary("Cambia el estado administrativo a Fuera de Servicio o Dado de Baja si no hay órdenes abiertas.")]
    [ProducesResponseType<VehiculoDetailDto>(200)]
    public async Task<ActionResult<VehiculoDetailDto>> ChangeState(int id, VehiculoEstadoDto dto)
    {
        var result = await service.ChangeStateAsync(id, dto);
        Log("cambio administrativo de estado", id);
        return Ok(result);
    }

    [HttpPost("{id:int}/imagen")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = 6 * 1024 * 1024)]
    [EndpointSummary("Carga o reemplaza la imagen PNG o JPEG del vehículo, de hasta 5 MB.")]
    [ProducesResponseType<VehiculoDetailDto>(200)]
    [ProducesResponseType<ApiErrorResponse>(413)]
    public async Task<ActionResult<VehiculoDetailDto>> UploadImage(int id, [FromForm] VehiculoImagenRequest request)
    {
        await using var stream = request.Archivo.OpenReadStream();
        var result = await service.UploadImageAsync(id, stream, request.Archivo.FileName);
        Log("imagen actualizada", id);
        return Ok(result);
    }

    private void Log(string action, int id) => logger.LogInformation(
        "Vehículo {VehiculoId}: {Action}. TraceId: {TraceId}", id, action, HttpContext.TraceIdentifier);
}
