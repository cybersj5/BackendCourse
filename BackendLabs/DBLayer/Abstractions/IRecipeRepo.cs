using DBLayer.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DBLayer.Abstractions
{
    public interface IRecipeRepo
    {
        Task<Recipe> GetRecipe(int recipeId);
        Task<IEnumerable<Recipe>> GetAllRecipes();
        Task<Recipe> CreateRecipe(Recipe recipe); 
        Task<Recipe> UpdateRecipe(Recipe recipe);
        Task DeleteRecipe(int recipeId);
        IQueryable<Recipe> GetRecipesQuery();
    }
}
