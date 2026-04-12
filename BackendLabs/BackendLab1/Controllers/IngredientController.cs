using BackendLab1.Dtos;
using DBLayer.Abstractions;
using DBLayer.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BackendLab1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IngredientController : ControllerBase
    {
        private readonly IIngredientRepo _ingredientRepo;
        private readonly IRecipeRepo _recipeRepo;

        public IngredientController(IIngredientRepo ingredientRepo, IRecipeRepo recipeRepo)
        {
            _ingredientRepo = ingredientRepo;
            _recipeRepo = recipeRepo;

        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<IngredientDto>>> GetAll()
        {
            var items = await _ingredientRepo.GetAllAsync();
            var dtos = items.Select(c => new IngredientDto { Id = c.Id, Name = c.Name });
            return Ok(dtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<IngredientDto>> GetById(int id)
        {
            var item = await _ingredientRepo.GetByIdAsync(id);
            if (item == null) return NotFound();

            return Ok(new IngredientDto { Id = item.Id, Name = item.Name });
        }

        // Старый метод без query-параметров

        //[HttpGet("{id}/recipes")]
        //public async Task<ActionResult<RecipeDto>> GetRecipesById(int id)
        //{
        //    // 1. Проверяем, существует ли ингредиент
        //    var ingredient = await _ingredientRepo.GetByIdAsync(id);
        //    if (ingredient == null)
        //        return NotFound($"Ингредиент с ID {id} не найден.");

        //    // 2. Получаем рецепты из репозитория
        //    var recipes = await _ingredientRepo.GetRecipesById(id);

        //    // 3. Маппим в DTO (формат идентичен задаче C)
        //    var dtos = recipes.Select(MapToRecipeResponseDto).ToList();

        //    return Ok(dtos);
        //}

        [HttpGet("{id}/recipes")]
        public async Task<IActionResult> GetRecipesByIngredient(int id, [FromQuery] string? include, [FromQuery] string? select)
        {
            var ingredient = await _ingredientRepo.GetByIdAsync(id);
            if (ingredient == null)
                return NotFound();

            var recipes = await _ingredientRepo.GetRecipesByIngredientIdAsync(id, include, select);
            return Ok(recipes);
        }

        [HttpPost]
        public async Task<ActionResult<IngredientDto>> Create(CreateIngredientDto dto)
        {
            if (await _ingredientRepo.ExistsByNameAsync(dto.Name))
            {
                return Conflict("Аллерген с таким названием уже существует.");
            }

            var new_ingredient = new Ingredient { Name = dto.Name };
            await _ingredientRepo.AddAsync(new_ingredient);

            return CreatedAtAction(nameof(GetById), new { id = new_ingredient.Id }, new IngredientDto { Id = new_ingredient.Id, Name = new_ingredient.Name });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CreateIngredientDto dto)
        {
            var existing = await _ingredientRepo.GetByIdAsync(id);
            if (existing == null) return NotFound();

            if (existing.Name != dto.Name && await _ingredientRepo.ExistsByNameAsync(dto.Name))
            {
                return Conflict("Аллерген с таким названием уже существует.");
            }

            existing.Name = dto.Name;
            _ingredientRepo.Update(existing);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _ingredientRepo.GetByIdAsync(id);
            if (item == null) return NotFound();

            _ingredientRepo.Delete(item);
            return NoContent();
        }

        

        private static RecipeResponseDto MapToRecipeResponseDto(Recipe recipe)
        {
            return new RecipeResponseDto
            {
                Id = recipe.Id,
                Title = recipe.Title,
                Description = recipe.Description,
                CookingTime = recipe.CookingTime,
                Difficulty = recipe.Difficulty,

                Cuisine = recipe.Cuisine != null ? new CuisineDto
                {
                    Id = recipe.Cuisine.Id,
                    Name = recipe.Cuisine.Name
                } : null,

                Allergens = recipe.RecipeAllergens?.Select(ra => new AllergenDto
                {
                    Id = ra.Allergen!.Id,
                    Name = ra.Allergen.Name
                }).ToList() ?? new List<AllergenDto>(),

                Ingredients = recipe.RecipeIngredients?.Select(ri => new RecipeIngredientResponseDto
                {
                    Id = ri.Ingredient!.Id,
                    Quantity = (int)ri.Quantity,
                    Measurement = (int)ri.Measurement,
                    IngredientName = ri.Ingredient.Name
                }).ToList() ?? new List<RecipeIngredientResponseDto>()
            };
        }
    }
}
