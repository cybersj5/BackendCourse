using BackendLab1.Dtos;
using DBLayer.Abstractions;
using DBLayer.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BackendLab1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AllergenController : ControllerBase
    {
        private readonly IAllergenRepo _allergenRepo;

        public AllergenController(IAllergenRepo allergenRepo)
        {
            _allergenRepo = allergenRepo;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AllergenDto>>> GetAll()
        {
            var items = await _allergenRepo.GetAllAsync();
            var dtos = items.Select(c => new AllergenDto { Id = c.Id, Name = c.Name });
            return Ok(dtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AllergenDto>> GetById(int id)
        {
            var item = await _allergenRepo.GetByIdAsync(id);
            if (item == null) return NotFound();

            return Ok(new AllergenDto { Id = item.Id, Name = item.Name });
        }

        [HttpPost]
        public async Task<ActionResult<AllergenDto>> Create(CreateAllergenDto dto)
        {
            if (await _allergenRepo.ExistsByNameAsync(dto.Name))
            {
                return Conflict("Аллерген с таким названием уже существует.");
            }

            var new_allergen = new Allergen { Name = dto.Name };
            await _allergenRepo.AddAsync(new_allergen);

            return CreatedAtAction(nameof(GetById), new { id = new_allergen.Id }, new AllergenDto { Id = new_allergen.Id, Name = new_allergen.Name });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CreateAllergenDto dto)
        {
            var existing = await _allergenRepo.GetByIdAsync(id);
            if (existing == null) return NotFound();

            if (existing.Name != dto.Name && await _allergenRepo.ExistsByNameAsync(dto.Name))
            {
                return Conflict("Аллерген с таким названием уже существует.");
            }

            existing.Name = dto.Name;
            _allergenRepo.Update(existing);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _allergenRepo.GetByIdAsync(id);
            if (item == null) return NotFound();

            _allergenRepo.Delete(item);
            return NoContent();
        }
    }
}
