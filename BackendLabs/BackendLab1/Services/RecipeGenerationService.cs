using DBLayer.Abstractions;
using DBLayer.Enums;
using DBLayer.Models;

namespace BackendLab1.Services
{
    public class RecipeGenerationService : IRecipeGenerationService
    {
        private readonly IOpenRouterService _openRouterService;
        private readonly IRecipeRepo _recipeRepo;
        private readonly ICuisineRepo _cuisineRepo;
        private readonly IAllergenRepo _allergenRepo;
        private readonly IIngredientRepo _ingredientRepo;
        private readonly ILogger<RecipeGenerationService> _logger;

        public RecipeGenerationService(
            IOpenRouterService openRouterService,
            IRecipeRepo recipeRepo,
            ICuisineRepo cuisineRepo,
            IAllergenRepo allergenRepo,
            IIngredientRepo ingredientRepo,
            ILogger<RecipeGenerationService> logger)
        {
            _openRouterService = openRouterService;
            _recipeRepo = recipeRepo;
            _cuisineRepo = cuisineRepo;
            _allergenRepo = allergenRepo;
            _ingredientRepo = ingredientRepo;
            _logger = logger;
        }

        public async Task GenerateAndSaveAsync(string prompt, string userId)
        {
            try
            {
                _logger.LogInformation($"Starting recipe generation for user {userId} with prompt: {prompt}");

                // 1. Вызываем LLM
                var generatedDto = await _openRouterService.GenerateRecipeAsync(prompt);

                if (generatedDto == null)
                {
                    throw new Exception("LLM returned empty or invalid response.");
                }

                // 2. Валидация и подготовка данных
                // Находим или создаем Кухню
                var cuisine = await _cuisineRepo.GetByNameAsync(generatedDto.CuisineName);
                if (cuisine == null)
                {
                    cuisine = new Cuisine { Name = generatedDto.CuisineName };
                    await _cuisineRepo.AddAsync(cuisine); // Предположим, что такой метод есть
                }

                // Находим или создаем Аллергены
                var allergenIds = new List<int>();
                foreach (var allergenName in generatedDto.AllergenNames)
                {
                    var allergen = await _allergenRepo.GetByNameAsync(allergenName);
                    if (allergen == null)
                    {
                        allergen = new Allergen { Name = allergenName };
                        await _allergenRepo.AddAsync(allergen);
                    }
                    allergenIds.Add(allergen.Id);
                }

                // Находим или создаем Ингредиенты
                var recipeIngredients = new List<RecipeIngredient>();
                foreach (var ingDto in generatedDto.Ingredients)
                {
                    var ingredient = await _ingredientRepo.GetByNameAsync(ingDto.Name);
                    if (ingredient == null)
                    {
                        ingredient = new Ingredient { Name = ingDto.Name };
                        await _ingredientRepo.AddAsync(ingredient);
                    }

                    // Парсим enum измерения
                    if (!Enum.TryParse<MeasurementEnum>(ingDto.Measurement.ToUpper(), out var measurement))
                    {
                        measurement = MeasurementEnum.Grams; // Дефолт, если LLM ошибся
                    }

                    recipeIngredients.Add(new RecipeIngredient
                    {
                        IngredientId = ingredient.Id,
                        Quantity = (int)ingDto.Quantity, // Приводим decimal к int, если нужно
                        Measurement = measurement
                    });
                }

                // 3. Создаем сам Рецепт
                var recipe = new Recipe
                {
                    Title = generatedDto.Title,
                    Description = generatedDto.Description,
                    CookingTime = generatedDto.CookingTime,
                    Difficulty = generatedDto.Difficulty,
                    CuisineId = cuisine.Id,
                    AuthorId = userId, // автор из токена

                    RecipeAllergens = allergenIds.Select(id => new RecipeAllergen { AllergenId = id }).ToList(),
                    RecipeIngredients = recipeIngredients
                };

                await _recipeRepo.CreateRecipe(recipe);

                _logger.LogInformation($"Recipe '{recipe.Title}' successfully created and saved.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to generate and save recipe.");
                throw; // Пробрасываем исключение, чтобы Hangfire сделал retry
            }
        }
    }
}
