using Domain.Entities;
using Domain.Enums;
using Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Services
{
    public record PricingDetails(
        Money PriceForPeriod,
        Money CategoryUpcharge,
        Money TotalPrice,
        Money Deposit);
    public class PricingService
    {
        private static readonly Dictionary<ScooterCategory, decimal> CategoryUpcharges = new()
        {
            [ScooterCategory.City] = 0m,
            [ScooterCategory.Mountain] = 0.20m,
            [ScooterCategory.Kids] = 0.10m
        };

        public PricingDetails CalculatePrice(Scooter scooter, DateRange period)
        {
            var basePrice = scooter.DailyRate.Multiply(period.Days);
            var upchargePercent = CategoryUpcharges[scooter.Category];
            var categoryUpcharge = basePrice.Multiply(upchargePercent);
            var totalPrice = basePrice.Add(categoryUpcharge);

            return new PricingDetails(
                PriceForPeriod: basePrice,
                CategoryUpcharge: categoryUpcharge,
                TotalPrice: totalPrice,
                Deposit: scooter.Deposit
            );
        }
    }
}
