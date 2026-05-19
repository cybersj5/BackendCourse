using DBLayer.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DBLayer.Abstractions
{
    public interface IIngredientRepo
    {
        Task<IEnumerable<Ingredient>> GetAllAsync();
        Task<Ingredient?> GetByIdAsync(int id);
        Task<Ingredient?> GetByNameAsync(string name);
        Task<Ingredient> AddAsync(Ingredient ingredient);
        void Update(Ingredient ingredient);
        void Delete(Ingredient ingredient);
        Task<bool> ExistsByNameAsync(string name);
        Task<IEnumerable<Recipe>> GetRecipesById(int id);
        
        Task<IEnumerable<object>> GetRecipesByIngredientIdAsync(int ingredientId, string? include, string? select);
    }
}
