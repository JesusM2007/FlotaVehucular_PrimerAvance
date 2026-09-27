using FlotaVehicular.Application.Interfaces;
using FlotaVehicular.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace FlotaVehicular.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class VehiculoController : Controller
{
    private readonly IVehiculoService _service;
    public VehiculoController(IVehiculoService service)
    {
        _service = service;
    }

    [HttpGet()]
    public async Task<IActionResult> GetAllAsync()
    {
        var response = await _service.GetAllAsync();
        if (response == null)
            return NotFound($"Not Vehiculo found!!!!");
        else
            return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var response = await _service.GetByIdAsync(id);
        if (response == null)
            return NotFound($"Vehiculo {id} not found!!!!");
        else
            return Ok(response);
    }

    [HttpPost()]
    public async Task<IActionResult> AddAsync(Vehiculo vehiculo)
    {
        var response = await _service.AddAsync(vehiculo);
        return Ok(response);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] Vehiculo vehiculo)
    {
        var response = await _service.GetByIdAsync(id);

        if (response == null)
        { 
            return NotFound($"Vehiculo {id} not found!!!!");
        }

        vehiculo.IdVehiculo = id;

        _service.Update(vehiculo);

        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var response = await _service.GetByIdAsync(id);

        if (response == null)
            return NotFound($"Vehiculo {id} not found!!!!");
        else
            _service.Delete(id);

        return Ok();
    }
}
