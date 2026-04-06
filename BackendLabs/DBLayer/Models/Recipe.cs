using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace DBLayer.Models
{
    [Table("Recipes")]
    public class Recipe
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        public string Title { get; set; } = default!;

        [Required]
        public string Description { get; set; } = default!;

        public int CookingTime { get; set; }

        public int Difficulty { get; set; } = 1;

        [ForeignKey(nameof(CuisineId))]
        public Cuisine? Cuisine { get; set; }

        public int? CuisineId { get; set; }

        public ICollection<RecipeAllergen>? RecipeAllergens { get; set; }
        public ICollection<RecipeIngredient>? RecipeIngredients { get; set; }
    }
}
