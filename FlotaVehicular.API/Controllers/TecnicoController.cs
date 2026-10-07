using FlotaVehicular.Domain.Entities;
using FlotaVehicular.Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FlotaVehicular.API.Controllers
{
    
    
    [Route("api/[controller]")]
    [ApiController]
    public class TecnicoController : Controller
    {
        private readonly ITecnicoRepository _service;

        public TecnicoController(ITecnicoRepository service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var response = await _service.GetAllAsync();
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var response = await _service.GetByIdAsync(id);
            if(response == null)
            {
                return NotFound("Tecnico no encontrado");
            }
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> AddAsync([FromBody] Tecnico tecnico)
        {
            var response = await _service.AddAsync(tecnico);
            return Ok(response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] Tecnico tecnico)
        {
            var response = await _service.GetByIdAsync(id);
            if(response == null)
            {
                return NotFound("Tecnico no encontrado");
            }
            tecnico.IdTecnico = id;
            _service.Update(tecnico);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _service.GetByIdAsync(id);
            if(response == null)
            {
                return NotFound("Tecnico no encontrado");
            }
            _service.Delete(id);
            return Ok();
        }

    }
    
}
