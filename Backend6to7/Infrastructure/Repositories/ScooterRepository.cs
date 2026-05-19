using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class ScooterRepository : IScooterRepository
    {
        private readonly AppDbContext _db;

        public ScooterRepository(AppDbContext db) => _db = db;

        public async Task<Scooter?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
            await _db.Scooters.FindAsync([id], cancellationToken: ct);
    }
}
