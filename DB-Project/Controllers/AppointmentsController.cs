using DB_Project.Interfaces;
using DB_Project.Models;
using Microsoft.AspNetCore.Mvc;

namespace DB_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentsController : ControllerBase
    {
        private readonly IGenericRepository<Appointment> _appointmentRepo;

        public AppointmentsController(IGenericRepository<Appointment> appointmentRepo)
        {
            _appointmentRepo = appointmentRepo;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_appointmentRepo.GetAll());

        [HttpGet("{id}")]
        public IActionResult GetById(string id)
        {
            var appointment = _appointmentRepo.GetById(id);
            return appointment == null ? NotFound() : Ok(appointment);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Appointment appointment)
        {
            if (appointment == null) return BadRequest();

            _appointmentRepo.Add(appointment);
            _appointmentRepo.Save();
            return CreatedAtAction(nameof(GetById), new { id = appointment.AppointmentId }, appointment);
        }

        [HttpPut("{id}")]
        public IActionResult Update(string id, [FromBody] Appointment appointment)
        {
            if (id != appointment.AppointmentId)
                return BadRequest("ID mismatch.");

            _appointmentRepo.Update(appointment);
            _appointmentRepo.Save();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(string id)
        {
            var existing = _appointmentRepo.GetById(id);
            if (existing == null) return NotFound();

            try
            {
                _appointmentRepo.Delete(id);
                _appointmentRepo.Save();
                return NoContent();
            }
            catch
            {
                return BadRequest("Cannot delete this appointment because it has a linked medical record.");
            }
        }
    }
}