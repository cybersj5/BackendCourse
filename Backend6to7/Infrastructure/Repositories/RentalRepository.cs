using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Domain.ValueObjects;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class RentalRepository : IRentalRepository
    {
        private readonly AppDbContext _db;

        public RentalRepository(AppDbContext db) => _db = db;

        public async Task<Rental?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
            await _db.Rentals.FindAsync([id], cancellationToken: ct);

        public async Task<bool> HasOverlappingAsync(
            Guid scooterId,
            DateRange period,
            IReadOnlyCollection<RentalStatus> blockingStatuses,
            Guid? excludeRentalId = null,
            CancellationToken ct = default)
        {
            var query = _db.Rentals.Where(r =>
                r.ScooterId == scooterId
                && blockingStatuses.Contains(r.Status)
                && r.Period.Start <= period.End
                && period.Start <= r.Period.End);

            if (excludeRentalId is Guid excludedId)
                query = query.Where(r => r.Id != excludedId);

            return await query.AnyAsync(ct);
        }

        public async Task AddAsync(Rental rental, CancellationToken ct = default) =>
            await _db.Rentals.AddAsync(rental, ct);

        public void Update(Rental rental) =>
            _db.Entry(rental).State = EntityState.Modified;
    }
}
