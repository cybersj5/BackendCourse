using BackendLab1.Dtos;
using DBLayer.Abstractions;
using DBLayer.Models;
using DBLayer.Repos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BackendLab1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecipeController : ControllerBase
    {
        private readonly IRecipeRepo _recipeRepo;
        public RecipeController(IRecipeRepo recipeRepo)
        {
            _recipeRepo = recipeRepo;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RecipeDto>>> GetRecipes()
        {
            var recipes = await _recipeRepo.GetAllRecipes();
            var dtos = recipes.Select(r => MapToDto(r)).ToList();
            return Ok(dtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<RecipeDto>> GetRecipe(int id)
        {
            var recipe = await _recipeRepo.GetRecipe(id);

            if (recipe == null)
            {
                return NotFound();
            }

            var dto = MapToDto(recipe);
            return Ok(dto);
        }

        [HttpPost]
        public async Task<ActionResult<RecipeDto>> CreateRecipe(RecipeDto recipeDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var recipeModel = new Recipe
            {
                Title = recipeDto.Title,
                Description = recipeDto.Description,
                CookingTime = recipeDto.CookingTime,
                Difficulty = recipeDto.Difficulty
            };

            var createdRecipe = await _recipeRepo.CreateRecipe(recipeModel);
            var createdDto = MapToDto(createdRecipe);

            return CreatedAtAction(nameof(GetRecipe), new { id = createdRecipe.Id }, createdDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRecipe(int id, RecipeDto recipeDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var recipeModel = new Recipe
            {
                Id = id,
                Title = recipeDto.Title,
                Description = recipeDto.Description,
                CookingTime = recipeDto.CookingTime,
                Difficulty = recipeDto.Difficulty
            };

            try
            {
                var updatedRecipe = await _recipeRepo.UpdateRecipe(recipeModel);
                var updatedDto = MapToDto(updatedRecipe);
                return Ok(updatedDto);
            }
            catch (ArgumentException ex) when (ex.Message.Contains("not found"))
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRecipe(int id)
        {
            await _recipeRepo.DeleteRecipe(id);
            return NoContent();
        }

        private static RecipeDto MapToDto(Recipe recipe)
        {
            return new RecipeDto
            {
                Id = recipe.Id,
                Title = recipe.Title,
                Description = recipe.Description,
                CookingTime = recipe.CookingTime,
                Difficulty = recipe.Difficulty
            };
        }
    }
}
