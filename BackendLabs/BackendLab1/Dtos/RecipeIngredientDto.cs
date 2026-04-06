using DBLayer.Enums;

namespace BackendLab1.Dtos
{
    public class RecipeIngredientDto
    {
        public int Id { get; set; }
        public int IngredientId { get; set; }
        public string IngredientName { get; set; } = default!;
        public decimal Quantity { get; set; }
        public int Measurement { get; set; } // int для enum
        public string MeasurementLabel => ((MeasurementEnum)Measurement).GetLabel();
    }
}
