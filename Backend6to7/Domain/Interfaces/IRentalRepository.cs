using Domain.Entities;
using Domain.Enums;
using Domain.ValueObjects;

namespace Domain.Interfaces
{
    public interface IRentalRepository
    {
        Task<Rental?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<bool> HasOverlappingAsync(
            Guid scooterId,
            DateRange period,
            IReadOnlyCollection<RentalStatus> blockingStatuses,
            Guid? excludeRentalId = null,
            CancellationToken ct = default);
        Task AddAsync(Rental rental, CancellationToken ct = default);
        void Update(Rental rental);
    }
}
