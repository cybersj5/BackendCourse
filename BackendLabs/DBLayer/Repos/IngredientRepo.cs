using DBLayer.Abstractions;
using DBLayer.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace DBLayer.Repos
{
    public class IngredientRepo : IIngredientRepo
    {
        private readonly RecipeContext _context;

        public IngredientRepo(RecipeContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Ingredient>> GetAllAsync()
        {
            return await _context.Ingredients.ToListAsync();
        }

        public async Task<Ingredient?> GetByIdAsync(int id)
        {
            return await _context.Ingredients.FindAsync(id);
        }

        public async Task<Ingredient> AddAsync(Ingredient ingredient)
        {
            _context.Ingredients.Add(ingredient);
            await _context.SaveChangesAsync();
            return ingredient;
        }

        public void Update(Ingredient ingredient)
        {
            _context.Ingredients.Update(ingredient);
            _context.SaveChanges();
        }

        public void Delete(Ingredient ingredient)
        {
            _context.Ingredients.Remove(ingredient);
            _context.SaveChanges();
        }

        public async Task<bool> ExistsByNameAsync(string name)
        {
            return await _context.Ingredients.AnyAsync(c => c.Name == name);
        }
        
        public async Task<IEnumerable<Recipe>> GetRecipesById(int id)
        {
            return await _context.Recipes
            // Фильтруем рецепты, у которых есть связь с нужным ингредиентом
            .Where(r => r.RecipeIngredients!.Any(ri => ri.IngredientId == id))

            // Подгружаем все связи для полного DTO
            .Include(r => r.Cuisine)
            .Include(r => r.RecipeAllergens!).ThenInclude(ra => ra!.Allergen)
            .Include(r => r.RecipeIngredients!).ThenInclude(ri => ri!.Ingredient)

            .ToListAsync();
        }
    }
}
