using DBLayer.Abstractions;
using DBLayer.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace DBLayer.Repos
{
    public class CuisineRepo : ICuisineRepo
    {
        private readonly RecipeContext _context;

        public CuisineRepo(RecipeContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Cuisine>> GetAllAsync()
        {
            return await _context.Cuisines.ToListAsync();
        }

        public async Task<Cuisine?> GetByIdAsync(int id)
        {
            return await _context.Cuisines.FindAsync(id);
        }
        public async Task<Cuisine?> GetByNameAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return null;

            return await _context.Cuisines
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Name == name);
        }

        public async Task<Cuisine> AddAsync(Cuisine cuisine)
        {
            _context.Cuisines.Add(cuisine);
            await _context.SaveChangesAsync();
            return cuisine;
        }

        public void Update(Cuisine cuisine)
        {
            _context.Cuisines.Update(cuisine);
            _context.SaveChanges();
        }

        public void Delete(Cuisine cuisine)
        {
            _context.Cuisines.Remove(cuisine);
            _context.SaveChanges();
        }

        public async Task<bool> ExistsByNameAsync(string name)
        {
            return await _context.Cuisines.AnyAsync(c => c.Name == name);
        }
    }
}
