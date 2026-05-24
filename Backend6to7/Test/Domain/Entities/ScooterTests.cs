using Domain.Entities;
using Domain.Enums;
using Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Test.Domain.Entities
{
    public class ScooterTests
    {
        [Fact]
        public void Create_ValidData_CreatesScooterWithCorrectProperties()
        {
            // Arrange
            var modelName = "Xiaomi M365";
            var serialNumber = "XM-001";
            var category = ScooterCategory.City;
            var dailyRate = new Money(500, "RUB");
            var deposit = new Money(3000, "RUB");
            var condition = ScooterCondition.Excellent;

            // Act
            var scooter = Scooter.Create(modelName, serialNumber, category, dailyRate, deposit, condition);

            // Assert
            Assert.NotNull(scooter);
            Assert.NotEqual(Guid.Empty, scooter.Id);
            Assert.Equal(modelName, scooter.ModelName);
            Assert.Equal(serialNumber, scooter.SerialNumber);
            Assert.Equal(category, scooter.Category);
            Assert.Equal(dailyRate, scooter.DailyRate);
            Assert.Equal(deposit, scooter.Deposit);
            Assert.Equal(condition, scooter.Condition);
        }
    }
}
