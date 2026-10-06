using FlotaVehicular.Application.Interfaces;
using FlotaVehicular.Domain.Entities;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;

namespace FlotaVehicular.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RepuestoController : Controller
    {
        private readonly IRepuestoService _service;

        public RepuestoController(IRepuestoService service)
        {
            _service = service;
        }

        //get all
        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var response = await _service.GetAllAsync();
            return Ok(response);
        }

        //getbyid
        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var response = await _service.GetByIdAsync(id);
            if(response == null)
            {
                return NotFound("Repuesto no encontrado");
            }
            return Ok(response);
        }

        //post
        [HttpPost]
        public async Task<IActionResult> AddAsync([FromBody] Repuesto repuesto)
        {
            var response = await _service.AddAsync(repuesto);
            return Ok(response);
        }

        //put
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] Repuesto repuesto)
        {
            var response = await _service.GetByIdAsync(id);
            if(response == null)
            {
                return NotFound("Repuesto no encontrado");
            }
            repuesto.IdRepuesto = id;
            _service.Update(repuesto);
            return Ok();
        }

        //delete
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _service.GetByIdAsync(id);
            if( response == null)
            {
                return NotFound("Repuesto no encontrado");
            }
            _service.Delete(id);
            return Ok();
        }
    }
}
