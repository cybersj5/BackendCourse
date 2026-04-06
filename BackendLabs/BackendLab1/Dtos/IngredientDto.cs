namespace BackendLab1.Dtos
{
    public class IngredientDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
    public class CreateIngredientDto
    {
        public string Name { get; set; }
    }
}
