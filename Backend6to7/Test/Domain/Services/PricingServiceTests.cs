using Domain.Entities;
using Domain.Enums;
using Domain.Services;
using Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Test.Domain.Services
{
    public class PricingServiceTests
    {
        private readonly PricingService _pricingService;

        public PricingServiceTests()
        {
            _pricingService = new PricingService();
        }

        [Fact]
        public void CalculatePrice_CityScooter_NoUpcharge()
        {
            // Arrange
            var scooter = Scooter.Create(
                "Xiaomi M365", "SN001", ScooterCategory.City,
                new Money(500, "RUB"), new Money(3000, "RUB"),
                ScooterCondition.Excellent);

            var period = new DateRange(new DateOnly(2025, 1, 1), new DateOnly(2025, 1, 3)); // 3 дня

            // Act
            var result = _pricingService.CalculatePrice(scooter, period);

            // Assert
            Assert.Equal(1500m, result.PriceForPeriod.Amount); // 500 * 3
            Assert.Equal(0m, result.CategoryUpcharge.Amount); // City = 0%
            Assert.Equal(1500m, result.TotalPrice.Amount); // 1500 + 0
            Assert.Equal(3000m, result.Deposit.Amount);
        }

        [Fact]
        public void CalculatePrice_MountainScooter_20PercentUpcharge()
        {
            // Arrange
            var scooter = Scooter.Create(
                "Segway Ninebot", "SN002", ScooterCategory.Mountain,
                new Money(800, "RUB"), new Money(5000, "RUB"),
                ScooterCondition.Good);

            var period = new DateRange(new DateOnly(2025, 1, 1), new DateOnly(2025, 1, 3)); // 3 дня

            // Act
            var result = _pricingService.CalculatePrice(scooter, period);

            // Assert
            Assert.Equal(2400m, result.PriceForPeriod.Amount); // 800 * 3
            Assert.Equal(480m, result.CategoryUpcharge.Amount); // 2400 * 0.20
            Assert.Equal(2880m, result.TotalPrice.Amount); // 2400 + 480
            Assert.Equal(5000m, result.Deposit.Amount);
        }

        [Fact]
        public void CalculatePrice_KidsScooter_10PercentUpcharge()
        {
            // Arrange
            var scooter = Scooter.Create(
                "Kids Pro", "SN003", ScooterCategory.Kids,
                new Money(300, "RUB"), new Money(2000, "RUB"),
                ScooterCondition.Excellent);

            var period = new DateRange(new DateOnly(2025, 1, 1), new DateOnly(2025, 1, 5)); // 5 дней

            // Act
            var result = _pricingService.CalculatePrice(scooter, period);

            // Assert
            Assert.Equal(1500m, result.PriceForPeriod.Amount); // 300 * 5
            Assert.Equal(150m, result.CategoryUpcharge.Amount); // 1500 * 0.10
            Assert.Equal(1650m, result.TotalPrice.Amount); // 1500 + 150
            Assert.Equal(2000m, result.Deposit.Amount);
        }

        [Fact]
        public void CalculatePrice_SingleDay_CorrectCalculation()
        {
            // Arrange
            var scooter = Scooter.Create(
                "Test", "SN004", ScooterCategory.City,
                new Money(1000, "RUB"), new Money(4000, "RUB"),
                ScooterCondition.Worn);

            var period = new DateRange(new DateOnly(2025, 1, 1), new DateOnly(2025, 1, 1)); // 1 день

            // Act
            var result = _pricingService.CalculatePrice(scooter, period);

            // Assert
            Assert.Equal(1000m, result.PriceForPeriod.Amount);
            Assert.Equal(0m, result.CategoryUpcharge.Amount);
            Assert.Equal(1000m, result.TotalPrice.Amount);
        }

        [Fact]
        public void CalculatePrice_ReturnsNewInstance_EachCall()
        {
            // Arrange
            var scooter = Scooter.Create("Test", "SN005", ScooterCategory.City,
                new Money(500), new Money(3000), ScooterCondition.Excellent);
            var period = new DateRange(new DateOnly(2025, 1, 1), new DateOnly(2025, 1, 2));

            // Act
            var result1 = _pricingService.CalculatePrice(scooter, period);
            var result2 = _pricingService.CalculatePrice(scooter, period);

            // Assert
            Assert.NotSame(result1, result2);
            Assert.Equal(result1, result2); // Но значения равны
        }
    }
}
