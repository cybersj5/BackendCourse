using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces
{
    public interface IScooterRepository
    {
        Task<Scooter?> GetByIdAsync(Guid id, CancellationToken ct = default);
    }
}
