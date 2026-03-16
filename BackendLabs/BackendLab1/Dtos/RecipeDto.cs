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
    }
}
