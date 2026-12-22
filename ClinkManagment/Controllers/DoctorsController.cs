using ClinkManagment.DTOs.Clinc;
using ClinkManagment.DTOs.Doctor;
using ClinkManagment.Services.Classes;
using ClinkManagment.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinkManagment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorsController : ControllerBase
    {
        private readonly IDocotorService _docotorService;

        public DoctorsController(IDocotorService docotorService)
        {
            _docotorService = docotorService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<DoctorDto>>> GetAll(CancellationToken ct )
        {
            return Ok(await _docotorService.GetAllAsync(ct));
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DoctorDto>> GetById(int id , CancellationToken ct )
        {
            var doctor = await _docotorService.GetByIdAsync(id, ct);
            return doctor is null ? NotFound() : Ok(doctor); 
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<DoctorDto>> Create(CreateDoctorDto createDoctorDto , CancellationToken ct)
        {
            var doctor = await _docotorService.CreateAsync(createDoctorDto, ct);
            return CreatedAtAction(nameof(GetById), new { id = doctor.Id }, doctor);

        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, UpdateDoctorDto updateDoctorDto, CancellationToken ct)
        {
            return await _docotorService.UpdateAsync(id, updateDoctorDto, ct) ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            return await _docotorService.DeleteAsync(id, ct) ? NoContent() : NotFound();
        }
    }
}
