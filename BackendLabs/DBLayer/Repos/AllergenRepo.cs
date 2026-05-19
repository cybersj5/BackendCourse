using DBLayer.Abstractions;
using DBLayer.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace DBLayer.Repos
{
    public class AllergenRepo : IAllergenRepo
    {
        private readonly RecipeContext _context;

        public AllergenRepo(RecipeContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Allergen>> GetAllAsync()
        {
            return await _context.Allergens.ToListAsync();
        }

        public async Task<Allergen?> GetByIdAsync(int id)
        {
            return await _context.Allergens.FindAsync(id);
        }
        public async Task<Allergen> GetByNameAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return null;

            return await _context.Allergens
                .AsNoTracking() // 👈 Оптимизация: не отслеживать изменения
                .FirstOrDefaultAsync(a => a.Name == name);
        }

        public async Task<Allergen> AddAsync(Allergen allergen)
        {
            _context.Allergens.Add(allergen);
            await _context.SaveChangesAsync();
            return allergen;
        }

        public void Update(Allergen allergen)
        {
            _context.Allergens.Update(allergen);
            _context.SaveChanges();
        }

        public void Delete(Allergen allergen)
        {
            _context.Allergens.Remove(allergen);
            _context.SaveChanges();
        }

        public async Task<bool> ExistsByNameAsync(string name)
        {
            return await _context.Allergens.AnyAsync(c => c.Name == name);
        }
        
    }
}
