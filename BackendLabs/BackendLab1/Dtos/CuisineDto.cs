namespace BackendLab1.Dtos
{
    public class CuisineDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
    public class CreateCuisineDto
    {
        public string Name { get; set; }
    }

    public class CuisineDtoResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
    }
}
