using DB_Project.Interfaces;
using DB_Project.Models;
using Microsoft.AspNetCore.Mvc;

namespace DB_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PetsController : ControllerBase
    {
        private readonly IGenericRepository<Pet> _petRepo;

        public PetsController(IGenericRepository<Pet> petRepo)
        {
            _petRepo = petRepo;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_petRepo.GetAll());

        [HttpGet("{id}")]
        public IActionResult GetById(string id)
        {
            var pet = _petRepo.GetById(id);
            return pet == null ? NotFound() : Ok(pet);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Pet pet)
        {
            if (pet == null) return BadRequest();

            _petRepo.Add(pet);
            _petRepo.Save();
            return CreatedAtAction(nameof(GetById), new { id = pet.PetId }, pet);
        }

        [HttpPut("{id}")]
        public IActionResult Update(string id, [FromBody] Pet pet)
        {
            if (id != pet.PetId)
                return BadRequest("ID mismatch.");

            _petRepo.Update(pet);
            _petRepo.Save();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(string id)
        {
            var existing = _petRepo.GetById(id);
            if (existing == null) return NotFound();

            try
            {
                _petRepo.Delete(id);
                _petRepo.Save();
                return NoContent();
            }
            catch
            {
                return BadRequest("Cannot delete this pet because it has linked appointments.");
            }
        }
    }
}
