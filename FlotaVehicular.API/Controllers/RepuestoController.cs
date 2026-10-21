using FlotaVehicular.Application.Interfaces;
using FlotaVehicular.Domain.DTO;
using FlotaVehicular.Domain.Entities;

using Microsoft.AspNetCore.Mvc;

namespace FlotaVehicular.API.Controllers;

    [ApiController]
    [Route("api/[controller]")]
    public class RepuestoController : ControllerBase
    {
        private readonly IRepuestoService _service;

        public RepuestoController(IRepuestoService service)
        {
            _service = service;
        }

        // GET ALL
        [HttpGet]
        public async Task<IActionResult> GetAllAsync(
            [FromQuery] bool soloStockBajo = false)
        {
            var result = await _service.GetAllAsync(soloStockBajo);

            return StatusCode(result.Status, result);
        }

        // GET BY ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var result = await _service.GetByIdAsync(id);

            return StatusCode(result.Status, result);
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> AddAsync(
            [FromBody] RepuestoDto dto)
        {
            var result = await _service.AddAsync(dto);

            return StatusCode(result.Status, result);
        }

        // UPDATE
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateAsync(
            int id, [FromBody] RepuestoUpdateDto dto)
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
    }
