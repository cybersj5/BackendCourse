using BackendLab1.Dtos;
using BackendLab1.Extensions;
using BackendLab1.Services;
using DBLayer.Abstractions;
using DBLayer.Enums;
using DBLayer.Models;
using Hangfire;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;

namespace BackendLab1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecipeController : ControllerBase
    {
        private readonly IRecipeRepo _recipeRepo;
        private readonly ICuisineRepo _cuisineRepo;
        private readonly IAllergenRepo _allergenRepo;
        private readonly IIngredientRepo _ingredientRepo;
        private readonly IRecipeGenerationService _generationService;
        // UserManager нужен, если мы хотим получать данные юзера (имя, email) для ответа
        private readonly UserManager<IdentityUser> _userManager;

        public RecipeController(
            IRecipeRepo recipeRepo,
            ICuisineRepo cuisineRepo,
            IAllergenRepo allergenRepo,
            IIngredientRepo ingredientRepo,
            UserManager<IdentityUser> userManager,
            IRecipeGenerationService generationService)
        {
            _recipeRepo = recipeRepo;
            _cuisineRepo = cuisineRepo;
            _allergenRepo = allergenRepo;
            _ingredientRepo = ingredientRepo;
            _userManager = userManager;
            _generationService = generationService;
        }


        // Обычный GET без использования OData
        //[HttpGet]
        //public async Task<ActionResult<IEnumerable<RecipeResponseDto>>> GetRecipes()
        //{
        //    var recipes = await _recipeRepo.GetAllRecipes();
        //    var dtos = recipes.Select(MapToResponseDto).ToList();
        //    return Ok(dtos);
        //}

        [HttpGet]
        [EnableQuery(PageSize = 10)]
        public IActionResult GetRecipes()
        {
            return Ok(_recipeRepo.GetRecipesQuery());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<RecipeResponseDto>> GetRecipe(int id)
        {
            var recipe = await _recipeRepo.GetRecipe(id);
            if (recipe == null) return NotFound();

            return Ok(MapToResponseDto(recipe));
        }


        [HttpPost]
        [Authorize]
        public async Task<ActionResult<RecipeResponseDto>> CreateRecipe([FromBody] CreateRecipeRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // 1. Получаем ID текущего авторизованного пользователя
            string currentUserId = User.GetUserId();

            // 2. Проверяем, существует ли пользователь (на всякий случай)
            var user = await _userManager.FindByIdAsync(currentUserId);
            if (user == null)
                return Unauthorized("User not found.");

            // 3. Валидация связей (Кухня, Аллергены, Ингредиенты)
            var cuisineExists = await _cuisineRepo.GetByIdAsync(dto.CuisineId);
            if (cuisineExists == null)
                return BadRequest($"Кухня с ID {dto.CuisineId} не найдена.");

            if (dto.AllergenIds.Any())
            {
                var allergens = await _allergenRepo.GetAllAsync();
                var validAllergenIds = allergens.Select(a => a.Id).ToHashSet();
                var invalidIds = dto.AllergenIds.Where(id => !validAllergenIds.Contains(id));
                if (invalidIds.Any())
                    return BadRequest($"Аллергены с ID {string.Join(", ", invalidIds)} не найдены.");
            }

            if (dto.Ingredients.Any())
            {
                var ingredients = await _ingredientRepo.GetAllAsync();
                var validIngIds = ingredients.Select(i => i.Id).ToHashSet();
                var invalidIngIds = dto.Ingredients.Where(i => !validIngIds.Contains(i.IngredientId));
                if (invalidIngIds.Any())
                    return BadRequest($"Ингредиенты с ID {string.Join(", ", invalidIngIds.Select(i => i.IngredientId))} не найдены.");
            }

            // 4. Собираем сущность Recipe
            var recipeEntity = new Recipe
            {
                Title = dto.Title,
                Description = dto.Description,
                CookingTime = dto.CookingTime,
                Difficulty = dto.Difficulty,
                CuisineId = dto.CuisineId,

                // Устанавливаем автора из токена!
                AuthorId = currentUserId,

                // Связи
                RecipeAllergens = dto.AllergenIds.Select(id => new RecipeAllergen
                {
                    AllergenId = id
                }).ToList(),

                RecipeIngredients = dto.Ingredients.Select(i => new RecipeIngredient
                {
                    IngredientId = i.IngredientId,
                    Quantity = i.Quantity,
                    Measurement = (MeasurementEnum)i.Measurement
                }).ToList()
            };

            // 5. Сохраняем
            var created = await _recipeRepo.CreateRecipe(recipeEntity);

            return CreatedAtAction(nameof(GetRecipe), new { id = created.Id }, MapToResponseDto(created));
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateRecipe(int id, RecipeDto recipeDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            string currentUserId = User.GetUserId();

            var recipe = await _recipeRepo.GetRecipe(id);
            if (recipe == null) return NotFound();

            // ПРОВЕРКА ПРАВ: Только автор может менять
            if (recipe.AuthorId != currentUserId)
            {
                return Forbid(); // Возвращает HTTP 403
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

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRecipe(int id)
        {
            string currentUserId = User.GetUserId();

            var recipe = await _recipeRepo.GetRecipe(id);
            if (recipe == null) return NotFound();

            // ПРОВЕРКА ПРАВ
            if (recipe.AuthorId != currentUserId)
            {
                return Forbid(); // HTTP 403
            }
            await _recipeRepo.DeleteRecipe(id);
            return NoContent();
        }

        [Authorize]
        [HttpPost("generate")]
        public async Task<IActionResult> GenerateRecipe([FromBody] GenerateRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request.Prompt))
                return BadRequest("Prompt cannot be empty.");

            string currentUserId = User.GetUserId();

            // Ставим задачу в очередь Hangfire
            // Enqueue означает "выполнить асинхронно в фоне"
            var jobId = BackgroundJob.Enqueue(() =>
                _generationService.GenerateAndSaveAsync(request.Prompt, currentUserId));

            return Ok(new
            {
                status = "Генерация началась",
                jobId = jobId,
                message = "Проверьте статус задачи в дашборде Hangfire (/hangfire)"
            });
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
        private RecipeResponseDto MapToResponseDto(Recipe recipe)
        {
            return new RecipeResponseDto
            {
                Id = recipe.Id,
                Title = recipe.Title,
                Description = recipe.Description,
                CookingTime = recipe.CookingTime,
                Difficulty = recipe.Difficulty,

                // Заполняем автора
                Author = recipe.Author != null ? new UserDto
                {
                    Id = recipe.Author.Id,
                    UserName = recipe.Author.UserName,
                    Email = recipe.Author.Email
                } : null,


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
