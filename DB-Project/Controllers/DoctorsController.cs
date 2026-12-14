using DB_Project.Interfaces;
using DB_Project.Models;
using Microsoft.AspNetCore.Mvc;

namespace DB_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorsController : ControllerBase
    {
        private readonly IGenericRepository<Doctor> _doctorRepo;

        public DoctorsController(IGenericRepository<Doctor> doctorRepo)
        {
            _doctorRepo = doctorRepo;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_doctorRepo.GetAll());

        [HttpGet("{id}")]
        public IActionResult GetById(string id)
        {
            var doctor = _doctorRepo.GetById(id);
            return doctor == null ? NotFound() : Ok(doctor);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Doctor doctor)
        {
            if (doctor == null) return BadRequest();

            _doctorRepo.Add(doctor);
            _doctorRepo.Save();
            return CreatedAtAction(nameof(GetById), new { id = doctor.DoctorId }, doctor);
        }

        [HttpPut("{id}")]
        public IActionResult Update(string id, [FromBody] Doctor doctor)
        {
            if (id != doctor.DoctorId)
                return BadRequest("ID mismatch.");

            _doctorRepo.Update(doctor);
            _doctorRepo.Save();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(string id)
        {
            var existing = _doctorRepo.GetById(id);
            if (existing == null) return NotFound();

            try
            {
                _doctorRepo.Delete(id);
                _doctorRepo.Save();
                return NoContent();
            }
            catch
            {
                return BadRequest("Cannot delete this doctor because they have linked appointments.");
            }
        }
    }
}