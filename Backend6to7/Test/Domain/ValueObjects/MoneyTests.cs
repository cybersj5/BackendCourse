using Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Test.Domain.ValueObjects
{
    public class MoneyTests
    {
        [Fact]
        public void Constructor_ValidData_CreatesMoneyWithCorrectProperties()
        {
            // Act
            var money = new Money(100.50m, "RUB");

            // Assert
            Assert.Equal(100.50m, money.Amount);
            Assert.Equal("RUB", money.Currency);
        }

        [Fact]
        public void Constructor_NoCurrencySpecified_UsesDefaultRUB()
        {
            // Act
            var money = new Money(100.50m);

            // Assert
            Assert.Equal("RUB", money.Currency);
        }

        [Fact]
        public void Zero_ReturnsMoneyWithZeroAmount()
        {
            // Act
            var zero = Money.Zero;

            // Assert
            Assert.Equal(0m, zero.Amount);
            Assert.Equal("RUB", zero.Currency);
        }

        [Fact]
        public void IsZero_AmountIsZero_ReturnsTrue()
        {
            // Arrange
            var money = new Money(0m, "RUB");

            // Act & Assert
            Assert.True(money.IsZero());
        }

        [Fact]
        public void IsZero_AmountIsNotZero_ReturnsFalse()
        {
            // Arrange
            var money = new Money(100m, "RUB");

            // Act & Assert
            Assert.False(money.IsZero());
        }

        [Fact]
        public void Add_SameCurrency_ReturnsMoneyWithSummedAmount()
        {
            // Arrange
            var money1 = new Money(100m, "RUB");
            var money2 = new Money(50m, "RUB");

            // Act
            var result = money1.Add(money2);

            // Assert
            Assert.Equal(150m, result.Amount);
            Assert.Equal("RUB", result.Currency);
        }

        [Fact]
        public void Add_DifferentCurrency_ThrowsInvalidOperationException()
        {
            // Arrange
            var rub = new Money(100m, "RUB");
            var usd = new Money(10m, "USD");

            // Act & Assert
            var exception = Assert.Throws<InvalidOperationException>(() => rub.Add(usd));
            Assert.Equal("Currency mismatch: RUB vs USD", exception.Message);
        }

        [Fact]
        public void Multiply_PositiveFactor_ReturnsMoneyWithMultipliedAmount()
        {
            // Arrange
            var money = new Money(100m, "RUB");

            // Act
            var result = money.Multiply(2.5m);

            // Assert
            Assert.Equal(250m, result.Amount);
            Assert.Equal("RUB", result.Currency);
        }

        [Fact]
        public void Multiply_ZeroFactor_ReturnsMoneyWithZeroAmount()
        {
            // Arrange
            var money = new Money(100m, "RUB");

            // Act
            var result = money.Multiply(0m);

            // Assert
            Assert.Equal(0m, result.Amount);
            Assert.Equal("RUB", result.Currency);
        }
        [Fact]
        public void Records_AreImmutable_CannotModifyAfterCreation()
        {
            // Arrange
            var money = new Money(100m, "RUB");

            // Act - пытаемся изменить через with expression
            var modified = money with { Amount = 200m };

            // Assert
            Assert.Equal(100m, money.Amount); // Оригинал не изменился
            Assert.Equal(200m, modified.Amount); // Создан новый объект
        }

        [Fact]
        public void Records_ValueEquality_SameValuesAreEqual()
        {
            // Arrange
            var money1 = new Money(100m, "RUB");
            var money2 = new Money(100m, "RUB");

            // Act & Assert
            Assert.Equal(money1, money2);
            Assert.True(money1 == money2);
            Assert.Equal(money1.GetHashCode(), money2.GetHashCode());
        }
        [Fact]
        public void Records_ValueEquality_DifferentValuesAreNotEqual()
        {
            // Arrange
            var money1 = new Money(100m, "RUB");
            var money2 = new Money(200m, "RUB");

            // Act & Assert
            Assert.NotEqual(money1, money2);
            Assert.False(money1 == money2);
        }
    }
}
