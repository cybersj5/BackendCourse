using BackendLab1.Dtos;
using DBLayer.Abstractions;
using DBLayer.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BackendLab1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CuisineController : ControllerBase
    {
        private readonly ICuisineRepo _cuisineRepo;

        public CuisineController(ICuisineRepo cuisineRepo)
        {
            _cuisineRepo = cuisineRepo;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CuisineDto>>> GetAll()
        {
            var items = await _cuisineRepo.GetAllAsync();
            var dtos = items.Select(c => new CuisineDto { Id = c.Id, Name = c.Name });
            return Ok(dtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CuisineDto>> GetById(int id)
        {
            var item = await _cuisineRepo.GetByIdAsync(id);
            if (item == null) return NotFound();

            return Ok(new CuisineDto { Id = item.Id, Name = item.Name });
        }

        [HttpPost]
        public async Task<ActionResult<CuisineDto>> Create(CreateCuisineDto dto)
        {
            if (await _cuisineRepo.ExistsByNameAsync(dto.Name))
            {
                return Conflict("Кухня с таким названием уже существует.");
            }

            var new_cuisine = new Cuisine { Name = dto.Name };
            await _cuisineRepo.AddAsync(new_cuisine);

            return CreatedAtAction(nameof(GetById), new { id = new_cuisine.Id }, new CuisineDto { Id = new_cuisine.Id, Name = new_cuisine.Name });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CreateCuisineDto dto)
        {
            var existing = await _cuisineRepo.GetByIdAsync(id);
            if (existing == null) return NotFound();

            if (existing.Name != dto.Name && await _cuisineRepo.ExistsByNameAsync(dto.Name))
            {
                return Conflict("Кухня с таким названием уже существует.");
            }

            existing.Name = dto.Name;
            _cuisineRepo.Update(existing);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _cuisineRepo.GetByIdAsync(id);
            if (item == null) return NotFound();

            _cuisineRepo.Delete(item);
            return NoContent();
        }
    }
}
