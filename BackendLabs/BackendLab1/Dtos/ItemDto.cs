using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace BackendLab1.Dtos
{
    public class ItemDto
    {
        [Required]
        public string Name { get; set; }
        public string? Description { get; set; } = null;
        [Required]
        public int Price { get; set; }
        public int? Tax { get; set; } = null;
        public int? PriceWithTax => Tax.HasValue ? Price + Tax.Value : null;
    }
}
