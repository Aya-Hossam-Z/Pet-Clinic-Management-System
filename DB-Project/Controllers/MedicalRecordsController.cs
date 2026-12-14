using DB_Project.Interfaces;
using DB_Project.Models;
using Microsoft.AspNetCore.Mvc;

namespace DB_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicalRecordsController : ControllerBase
    {
        private readonly IGenericRepository<MedicalRecord> _recordRepo;

        public MedicalRecordsController(IGenericRepository<MedicalRecord> recordRepo)
        {
            _recordRepo = recordRepo;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_recordRepo.GetAll());

        [HttpGet("{id}")]
        public IActionResult GetById(string id)
        {
            var record = _recordRepo.GetById(id);
            return record == null ? NotFound() : Ok(record);
        }

        [HttpPost]
        public IActionResult Create([FromBody] MedicalRecord record)
        {
            if (record == null) return BadRequest();

            _recordRepo.Add(record);
            _recordRepo.Save();
            return CreatedAtAction(nameof(GetById), new { id = record.RecordId }, record);
        }

        [HttpPut("{id}")]
        public IActionResult Update(string id, [FromBody] MedicalRecord record)
        {
            if (id != record.RecordId)
                return BadRequest("ID mismatch.");

            _recordRepo.Update(record);
            _recordRepo.Save();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(string id)
        {
            var existing = _recordRepo.GetById(id);
            if (existing == null) return NotFound();

            try
            {
                _recordRepo.Delete(id);
                _recordRepo.Save();
                return NoContent();
            }
            catch
            {
                return BadRequest("Cannot delete this medical record because it has linked treatments.");
            }
        }
    }
}