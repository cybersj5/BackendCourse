using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace DBLayer.Models
{
    [Table("Cuisines")]
    [Index(nameof(Name), IsUnique = true)]
    public class Cuisine
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = default!;

        public ICollection<Recipe>? Recipes { get; set; }
    }
}
