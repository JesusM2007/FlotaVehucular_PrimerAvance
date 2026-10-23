using FlotaVehicular.Application.Interfaces;
using FlotaVehicular.Domain.DTO;
using FlotaVehicular.Domain.DTO.PatternResult;
using FlotaVehicular.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace FlotaVehicular.API.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    [ProducesResponseType<Result<object>>(500)]
    public class ProveedorController : ControllerBase
    {
        private readonly IProveedorService _service;

        public ProveedorController(IProveedorService service)
        {
            _service = service;
        }

        [HttpGet]
        [ProducesResponseType<Result<IEnumerable<ProveedorListDto>>>(200)]
        public async Task<IActionResult> GetAllAsync()
        {
            var result = await _service.GetAllAsync();
            return StatusCode(result.Status, result);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType<Result<ProveedorDetailDto>>(200)]
        [ProducesResponseType<Result<object>>(404)]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var result = await _service.GetByIdAsync(id);
            return StatusCode(result.Status, result);
        }

        [HttpPost]
        [ProducesResponseType<Result<ProveedorDetailDto>>(201)]
        [ProducesResponseType<Result<Dictionary<string, string[]>>>(400)]
        public async Task<IActionResult> AddAsync(
            [FromBody] ProveedorDto dto)
        {
            var result = await _service.AddAsync(dto);
            return StatusCode(result.Status, result);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType<Result<ProveedorDetailDto>>(200)]
        [ProducesResponseType<Result<Dictionary<string, string[]>>>(400)]
        [ProducesResponseType<Result<object>>(404)]
        public async Task<IActionResult> UpdateAsync(
            int id, [FromBody] ProveedorUpdateDto dto)
        {
            var result = await _service.UpdateAsync(id, dto);
            return StatusCode(result.Status, result);
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType<Result<int>>(200)]
        [ProducesResponseType<Result<object>>(404)]
        [ProducesResponseType<Result<object>>(409)]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var result = await _service.DeleteAsync(id);
            return StatusCode(result.Status, result);
        }
    }
}
