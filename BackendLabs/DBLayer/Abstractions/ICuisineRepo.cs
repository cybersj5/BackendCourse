using DBLayer.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DBLayer.Abstractions
{
    public interface ICuisineRepo
    {
        Task<IEnumerable<Cuisine>> GetAllAsync();
        Task<Cuisine?> GetByIdAsync(int id);
        Task<Cuisine?> GetByNameAsync(string name);
        Task<Cuisine> AddAsync(Cuisine cuisine);
        void Update(Cuisine cuisine);
        void Delete(Cuisine cuisine);
        Task<bool> ExistsByNameAsync(string name);
    }
}
