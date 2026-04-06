namespace BackendLab1.Dtos
{
    public class AllergenDto
    {
        public int Id { get; set; }
        public string Name { get; set; }

    }
    public class CreateAllergenDto
    {
        public string Name { get; set; }
    }

    public class AllergenDtoResponce
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
    }
}
