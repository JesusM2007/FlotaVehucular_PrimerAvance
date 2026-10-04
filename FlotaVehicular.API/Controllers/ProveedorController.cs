using FlotaVehicular.Application.Interfaces;
using FlotaVehicular.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace FlotaVehicular.API.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class ProveedorController : Controller
    {
        private readonly IProveedorService _service;

        public ProveedorController(IProveedorService service)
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

        //get by id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var response = await _service.GetByIdAsync(id);

            if (response == null)
            {
                return NotFound("Proveedor no encontrado");
            }
            return Ok(response);
        }

        //post
        [HttpPost]
        public async Task<IActionResult> AddAsync([FromBody] Proveedor proveedor)
        {
            var response = await _service.AddAsync(proveedor);
            return Ok(response);
        }

        //put
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] Proveedor proveedor)
        {
            var response = await _service.GetByIdAsync(id);
            
            if(response == null)
            {
                return NotFound("Proveedor no encontrado");
            }

            proveedor.IdProveedor = id;

            _service.Update(proveedor);
            return Ok();
        }

        //delete
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _service.GetByIdAsync(id);
            if(response == null)
            {
                return NotFound("Proveedor no encontrado");
            }

            _service.Delete(id);

            return Ok();
        }
    }
}
