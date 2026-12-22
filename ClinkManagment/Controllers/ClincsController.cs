using AutoMapper.Configuration.Annotations;
using ClinkManagment.DTOs.Clinc;
using ClinkManagment.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinkManagment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClincsController : ControllerBase
    {
        private readonly IClincService _clincService;

        public ClincsController(IClincService clincService)
        {
            _clincService = clincService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ClincDto>>> GetAll(CancellationToken ct )
        {
            return Ok(await _clincService.GetAllAsync(ct)); 
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ClincDto>> GetById(int id , CancellationToken ct)
        {
            var clinic = await _clincService.GetByIdAsync(id, ct); 
            return clinic is null ? NotFound() : Ok(clinic);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ClincDto>> Create(CreateClincDto createClincDto , CancellationToken ct)
        {
            var clinic = await _clincService.CreateAsync(createClincDto, ct);
            return CreatedAtAction(nameof(GetById), new { id = clinic.Id }, clinic);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id , UpdateClincDto updateClincDto , CancellationToken ct)
        {
            return await _clincService.UpdateAsync(id, updateClincDto, ct) ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id , CancellationToken ct)
        {
            return await _clincService.DeleteAsync(id, ct) ? NoContent() : NotFound(); 
        }

        [HttpPatch("{id:int}/status")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ChangeStatus(int id , UpdateClincStatusDto updateClincStatusDto, CancellationToken ct)
        {
            return await _clincService.ChangeStatusAsync(id, updateClincStatusDto, ct) ? NoContent() : NotFound(); 
        }


    }
}
