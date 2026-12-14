using DB_Project.Interfaces;
using DB_Project.Models;
using Microsoft.AspNetCore.Mvc;

namespace DB_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TreatmentsController : ControllerBase
    {
        private readonly IGenericRepository<Treatment> _treatmentRepo;

        public TreatmentsController(IGenericRepository<Treatment> treatmentRepo)
        {
            _treatmentRepo = treatmentRepo;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_treatmentRepo.GetAll());

        [HttpGet("{id}")]
        public IActionResult GetById(string id)
        {
            var treatment = _treatmentRepo.GetById(id);
            return treatment == null ? NotFound() : Ok(treatment);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Treatment treatment)
        {
            if (treatment == null) return BadRequest();

            _treatmentRepo.Add(treatment);
            _treatmentRepo.Save();
            return CreatedAtAction(nameof(GetById), new { id = treatment.TreatmentId }, treatment);
        }

        [HttpPut("{id}")]
        public IActionResult Update(string id, [FromBody] Treatment treatment)
        {
            if (id != treatment.TreatmentId)
                return BadRequest("ID mismatch.");

            _treatmentRepo.Update(treatment);
            _treatmentRepo.Save();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(string id)
        {
            var existing = _treatmentRepo.GetById(id);
            if (existing == null) return NotFound();

            _treatmentRepo.Delete(id);
            _treatmentRepo.Save();
            return NoContent();
        }
    }
}