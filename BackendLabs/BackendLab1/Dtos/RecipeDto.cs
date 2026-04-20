using System.ComponentModel.DataAnnotations;

namespace BackendLab1.Dtos
{
    public class RecipeDto
    {
        public int? Id { get; set; }
        [Required]
        [MaxLength(255)]
        public string Title { get; set; } = default!;

        [Required]
        public string Description { get; set; } = default!;

        [Range(1, int.MaxValue, ErrorMessage = "Время готовки должно быть положительным числом.")]
        public int CookingTime { get; set; }

        [Range(1, 5, ErrorMessage = "Сложность должна быть от 1 до 5.")]
        public int Difficulty { get; set; } = 1;
        

        public int? CuisineId { get; set; }
        public string? CuisineName { get; set; }

        public List<int>? AllergenIds { get; set; }
        public List<RecipeIngredientDto>? Ingredients { get; set; }
    }

    public class CreateRecipeRequestDto
    {
        public string Title { get; set; } = default!;
        public string Description { get; set; } = default!;
        public int CookingTime { get; set; }
        public int Difficulty { get; set; } = 1;

        // Связи
        public int CuisineId { get; set; }
        public List<int> AllergenIds { get; set; } = new();
        public List<RecipeIngredientRequestDto> Ingredients { get; set; } = new();
    }

    public class RecipeIngredientRequestDto
    {
        public int IngredientId { get; set; }
        public decimal Quantity { get; set; }
        public int Measurement { get; set; } // int для enum
    }
    // 2. DTO для ОТВЕТА (чтение)
    public class RecipeResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = default!;
        public string Description { get; set; } = default!;
        public int CookingTime { get; set; }
        public int Difficulty { get; set; }
        public UserDto? Author { get; set; }

        // Вложенные объекты
        public CuisineDto? Cuisine { get; set; }
        public List<AllergenDto> Allergens { get; set; } = new();
        public List<RecipeIngredientResponseDto> Ingredients { get; set; } = new();
    }
    public class RecipeIngredientResponseDto
    {
        public int Id { get; set; }
        public int Quantity { get; set; }
        public int Measurement { get; set; } // int
        public string IngredientName { get; set; } = default!;
    }

}
