using DBLayer.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DBLayer.Abstractions
{
    public interface IAllergenRepo
    {
        Task<IEnumerable<Allergen>> GetAllAsync();
        Task<Allergen?> GetByIdAsync(int id);
        Task<Allergen> GetByNameAsync(string name);
        Task<Allergen> AddAsync(Allergen allergen);
        void Update(Allergen allergen);
        void Delete(Allergen allergen);
        Task<bool> ExistsByNameAsync(string name);
    }
}
