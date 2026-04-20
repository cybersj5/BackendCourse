using DBLayer.Abstractions;
using DBLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DBLayer.Repos
{
    public class RecipeRepo : IRecipeRepo
    {
        private readonly RecipeContext _context;

        public RecipeRepo(RecipeContext context)
        {
            _context = context;
        }

        // Обновляем чтение с подгрузкой связей
        public async Task<Recipe?> GetRecipe(int recipeId)
        {
            return await _context.Recipes
                .Include(r => r.Author)
                .Include(r => r.Cuisine)
                .Include(r => r.RecipeAllergens!)
                    .ThenInclude(ra => ra!.Allergen)
                .Include(r => r.RecipeIngredients!)
                    .ThenInclude(ri => ri.Ingredient)
                .FirstOrDefaultAsync(r => r.Id == recipeId);
        }

        public async Task<IEnumerable<Recipe>> GetAllRecipes()
        {
            return await _context.Recipes
                .Include(r => r.Cuisine)
                .Include(r => r.RecipeAllergens!).ThenInclude(ra => ra!.Allergen)
                .Include(r => r.RecipeIngredients!).ThenInclude(ri => ri.Ingredient)
                .ToListAsync();
        }

        public async Task<Recipe> CreateRecipe(Recipe recipe)
        {
            _context.Recipes.Add(recipe);
            await _context.SaveChangesAsync();
            return recipe;
        }
        public async Task<Recipe> UpdateRecipe(Recipe recipe)
        {
            if (recipe == null)
            {
                throw new ArgumentNullException(nameof(recipe));
            }

            _context.Entry(recipe).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await RecipeExists(recipe.Id))
                {
                    throw new ArgumentException($"Recipe with id {recipe.Id} not found.");
                }
                else
                {
                    throw;
                }
            }

            return recipe;
        }
        public async Task DeleteRecipe(int recipeId)
        {
            var recipe = await _context.Recipes.FindAsync(recipeId);

            if (recipe != null)
            {
                _context.Recipes.Remove(recipe);
                await _context.SaveChangesAsync();
            }
        }

        public IQueryable<Recipe> GetRecipesQuery()
        {
            return _context.Recipes
                .AsNoTracking()
                .AsSplitQuery()
                .Include(r => r.Author)
                .Include(r => r.Cuisine)
                .Include(r => r.RecipeAllergens).ThenInclude(ra => ra.Allergen)
                .Include(r => r.RecipeIngredients).ThenInclude(ri => ri.Ingredient);
        }

        private async Task<bool> RecipeExists(int id)
        {
            return await _context.Recipes.AnyAsync(e => e.Id == id);
        }
    }
}
