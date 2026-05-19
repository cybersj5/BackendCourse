using Domain.Enums;
using Domain.Exceptions;
using Domain.Services;
using Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Rental
    {
        public Guid Id { get; private set; }
        public Guid ScooterId { get; private set; }
        public Guid UserId { get; private set; }
        public DateRange Period { get; private set; } = null!;
        public Money TotalPrice { get; private set; } = null!;
        public Money PriceForPeriod { get; private set; } = null!;
        public Money DepositAmount { get; private set; } = null!;
        public RentalStatus Status { get; private set; }
        public DateTime CreatedOn { get; private set; }
        public DateTime? ReturnedOn { get; private set; }
        public DateTime? CancelledOn { get; private set; }
        private Rental() { }

        public static Rental Reserve(Guid scooterId, Guid userId, DateRange period,
            PricingDetails pricing, DateTime createdAt)
        {
            if (!period.IsValid())
                throw new BusinessRuleViolationException("Invalid date range: end must be >= start");

            return new Rental
            {
                Id = Guid.NewGuid(),
                ScooterId = scooterId,
                UserId = userId,
                Period = period,
                PriceForPeriod = pricing.PriceForPeriod,
                TotalPrice = pricing.TotalPrice,
                DepositAmount = pricing.Deposit,
                Status = RentalStatus.Reserved,
                CreatedOn = createdAt
            };
        }
        public void Activate()
        {
            if (Status != RentalStatus.Reserved)
                throw new BusinessRuleViolationException("Can only activate RESERVED rental");
            Status = RentalStatus.Active;
        }

        public void Return(DateTime returnedAt)
        {
            if (Status != RentalStatus.Active)
                throw new BusinessRuleViolationException("Can only return ACTIVE rental");
            Status = RentalStatus.Returned;
            ReturnedOn = returnedAt;
        }

        public void Cancel(DateTime cancelledAt)
        {
            if (Status != RentalStatus.Reserved)
                throw new BusinessRuleViolationException("Can only cancel RESERVED rental");
            Status = RentalStatus.Cancelled;
            CancelledOn = cancelledAt;
        }
    }
}
