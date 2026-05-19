using System.Text.Json.Serialization;

namespace BackendLab1.Dtos
{
    public class GeneratedRecipeDto
    {
        [JsonPropertyName("title")]
        public string Title { get; set; } = default!;

        [JsonPropertyName("description")]
        public string Description { get; set; } = default!;

        [JsonPropertyName("cooking_time_minutes")]
        public int CookingTime { get; set; }

        [JsonPropertyName("difficulty")]
        public int Difficulty { get; set; } // 1-5

        [JsonPropertyName("cuisine_name")]
        public string CuisineName { get; set; } = default!;

        [JsonPropertyName("ingredients")]
        public List<GeneratedIngredientDto> Ingredients { get; set; } = new();

        [JsonPropertyName("allergens")]
        public List<string> AllergenNames { get; set; } = new();
    }

    // Вложенный объект для ингредиента
    public class GeneratedIngredientDto
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = default!;

        [JsonPropertyName("quantity")]
        public decimal Quantity { get; set; }

        [JsonPropertyName("measurement")]
        public string Measurement { get; set; } = default!; // "GRAMS", "PIECES", "MILLILITERS"
    }

    public class GenerateRequestDto
    {
        public string Prompt { get; set; } = default!;
    }
}
