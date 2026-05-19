using BackendLab1.Dtos;

namespace BackendLab1.Services
{
    public interface IOpenRouterService
    {
        Task<GeneratedRecipeDto?> GenerateRecipeAsync(string prompt);
    }
}
