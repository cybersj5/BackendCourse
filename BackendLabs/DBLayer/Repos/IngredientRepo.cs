using DBLayer.Abstractions;
using DBLayer.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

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

        public async Task<Ingredient?> GetByNameAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return null;

            return await _context.Ingredients
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Name == name);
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

        public async Task<IEnumerable<object>> GetRecipesByIngredientIdAsync(int ingredientId, string? include, string? select)
        {
            // 1. Базовый фильтр
            var query = _context.Recipes
                .AsNoTracking()
                .Where(r => r.RecipeIngredients.Any(ri => ri.IngredientId == ingredientId))
                .AsQueryable();

            // 2. Обработка include (быстрый поиск через HashSet)
            if (!string.IsNullOrWhiteSpace(include))
            {
                var set = new HashSet<string>(include.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries), StringComparer.OrdinalIgnoreCase);

                if (set.Contains("Cuisine")) query = query.Include(r => r.Cuisine);
                if (set.Contains("Ingredients")) query = query.Include(r => r.RecipeIngredients).ThenInclude(ri => ri.Ingredient);
                if (set.Contains("Allergens")) query = query.Include(r => r.RecipeAllergens).ThenInclude(ra => ra.Allergen);
            }

            // 3. Обработка select (Dynamic LINQ проекция)
            if (!string.IsNullOrWhiteSpace(select))
            {
                // Приводим к PascalCase, так как EF Core требует точные имена свойств
                var fields = select.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                                   .Select(f => char.ToUpperInvariant(f[0]) + f[1..]);

                return await query.Select($"new ({string.Join(", ", fields)})")
                                  .Cast<object>()
                                  .ToListAsync();
            }

            // 4. Если select не указан → возвращаем полные сущности
            return await query.Cast<object>().ToListAsync();
        }
    }
}
