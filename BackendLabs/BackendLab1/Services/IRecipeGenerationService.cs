namespace BackendLab1.Services
{
    public interface IRecipeGenerationService
    {
        Task GenerateAndSaveAsync(string prompt, string userId);
    }
}
