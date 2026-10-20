using FlotaVehicular.API.Models;
using FlotaVehicular.Application.DTO;
using FlotaVehicular.Application.Interfaces;
using FlotaVehicular.Domain.DTO.PatternResult;
using Microsoft.AspNetCore.Mvc;

namespace FlotaVehicular.API.Controllers;

[ApiController]
[Route("api/vehiculos")]
public class VehiculoController : ControllerBase
{
    private readonly IVehiculoService _service;

    public VehiculoController(IVehiculoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAsync(
        [FromQuery] VehiculoFiltroDto filtro)
    {
        var result = await _service.GetAllAsync(filtro);

        return StatusCode(result.Status, result);
    }


    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var result = await _service.GetByIdAsync(id);

        return StatusCode(result.Status, result);
    }


    [HttpPost]
    public async Task<IActionResult> AddAsync(
        [FromBody] VehiculoCreateDto dto)
    {
        var result = await _service.AddAsync(dto);

        return StatusCode(result.Status, result);
    }


    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAsync(
        int id, [FromBody] VehiculoUpdateDto dto)
    {
        var result = await _service.UpdateAsync(id, dto);

        return StatusCode(result.Status, result);
    }


    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var result = await _service.DeleteAsync(id);

        return StatusCode(result.Status, result);
    }


    [HttpPatch("{id:int}/estado")]
    public async Task<IActionResult> ChangeStateAsync(
        int id, [FromBody] VehiculoEstadoDto dto)
    {
        var result = await _service.ChangeStateAsync(id, dto);

        return StatusCode(result.Status, result);
    }

    [HttpPost("{id:int}/imagen")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<IActionResult> UploadImageAsync(
        int id, [FromForm] IFormFile Archivo)
    {
        if (Archivo is null || Archivo.Length == 0)
            return BadRequest(
                Result<object>.Failure(
                    400, "Bad Request",
                    "Debe seleccionar una imagen."));

        await using var stream = Archivo.OpenReadStream();

        var result = await _service.UploadImageAsync(
            id, stream, Archivo.FileName);

        return StatusCode(result.Status, result);
    }
}
