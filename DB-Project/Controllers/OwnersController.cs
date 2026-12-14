using DB_Project.Interfaces;
using DB_Project.Models;
using DB_Project.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace DB_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OwnersController : ControllerBase
    {
        private readonly IGenericRepository<Owner> _ownerRepo;

        public OwnersController(GenericRepository<Owner> ownerRepo)
        {
            _ownerRepo = ownerRepo;
        }

        // GET: api/Owners
        [HttpGet]
        public IActionResult GetAll()
        {
            var owners = _ownerRepo.GetAll();
            return Ok(owners);
        }

        // GET: api/Owners/100000001
        [HttpGet("{id}")]
        public IActionResult GetById(string id)
        {
            var owner = _ownerRepo.GetById(id);
            if (owner == null)
                return NotFound($"Owner with ID {id} not found.");

            return Ok(owner);
        }

        // POST: api/Owners
        [HttpPost]
        public IActionResult Create([FromBody] Owner owner)
        {
            if (owner == null)
                return BadRequest();

            _ownerRepo.Add(owner);
            _ownerRepo.Save();
            return CreatedAtAction(nameof(GetById), new { id = owner.OwnerId }, owner);
        }

        // PUT: api/Owners/100000001
        [HttpPut("{id}")]
        public IActionResult Update(string id, [FromBody] Owner owner)
        {
            if (id != owner.OwnerId)
                return BadRequest("ID mismatch.");

            var existing = _ownerRepo.GetById(id);
            if (existing == null)
                return NotFound();

            existing.FullName = owner.FullName;
            existing.Phone = owner.Phone;
            existing.Email = owner.Email;
            existing.Address = owner.Address;

            _ownerRepo.Update(existing);
            _ownerRepo.Save();
            return NoContent();
        }

        // DELETE: api/Owners/100000001
        [HttpDelete("{id}")]
        public IActionResult Delete(string id)
        {
            var existing = _ownerRepo.GetById(id);
            if (existing == null)
                return NotFound();

            try
            {
                _ownerRepo.Delete(id);
                _ownerRepo.Save();
                return NoContent();
            }
            catch
            {
                return BadRequest("Cannot delete this owner because they have linked pets.");
            }
        }
    }
}