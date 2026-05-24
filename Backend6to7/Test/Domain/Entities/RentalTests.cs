using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Domain.Services;
using Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Test.Domain.Entities
{
    public class RentalTests
    {
        private readonly PricingDetails _testPricing;

        public RentalTests()
        {
            _testPricing = new PricingDetails(
                PriceForPeriod: new Money(1000, "RUB"),
                CategoryUpcharge: new Money(200, "RUB"),
                TotalPrice: new Money(1200, "RUB"),
                Deposit: new Money(3000, "RUB")
            );
        }

        [Fact]
        public void Reserve_ValidData_CreatesRentalWithReservedStatus()
        {
            // Arrange
            var scooterId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            var startDate = DateOnly.FromDateTime(DateTime.Today);
            var endDate = startDate.AddDays(2);
            var period = new DateRange(startDate, endDate);
            var createdAt = DateTime.UtcNow;

            // Act
            var rental = Rental.Reserve(scooterId, userId, period, _testPricing, createdAt);

            // Assert
            Assert.NotNull(rental);
            Assert.NotEqual(Guid.Empty, rental.Id);
            Assert.Equal(scooterId, rental.ScooterId);
            Assert.Equal(userId, rental.UserId);
            Assert.Equal(period, rental.Period);
            Assert.Equal(_testPricing.PriceForPeriod, rental.PriceForPeriod);
            Assert.Equal(_testPricing.TotalPrice, rental.TotalPrice);
            Assert.Equal(_testPricing.Deposit, rental.DepositAmount);
            Assert.Equal(RentalStatus.Reserved, rental.Status);
            Assert.Equal(createdAt, rental.CreatedOn);
            Assert.Null(rental.ReturnedOn);
            Assert.Null(rental.CancelledOn);
        }

        [Fact]
        public void Reserve_InvalidPeriod_ThrowsBusinessRuleViolationException()
        {
            // Arrange
            var startDate = DateOnly.FromDateTime(DateTime.Today.AddDays(5));
            var endDate = DateOnly.FromDateTime(DateTime.Today); // End before start!
            var period = new DateRange(startDate, endDate);

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleViolationException>(() =>
                Rental.Reserve(Guid.NewGuid(), Guid.NewGuid(), period, _testPricing, DateTime.UtcNow));

            Assert.Equal("Invalid date range: end must be >= start", exception.Message);
        }

        [Fact]
        public void Activate_FromReservedStatus_ChangesStatusToActive()
        {
            // Arrange
            var rental = Rental.Reserve(Guid.NewGuid(), Guid.NewGuid(),
                new DateRange(DateOnly.MinValue, DateOnly.MaxValue),
                _testPricing, DateTime.UtcNow);

            Assert.Equal(RentalStatus.Reserved, rental.Status);

            // Act
            rental.Activate();

            // Assert
            Assert.Equal(RentalStatus.Active, rental.Status);
        }

        [Fact]
        public void Activate_FromNonReservedStatus_ThrowsBusinessRuleViolationException()
        {
            // Arrange
            var rental = Rental.Reserve(Guid.NewGuid(), Guid.NewGuid(),
                new DateRange(DateOnly.MinValue, DateOnly.MaxValue),
                _testPricing, DateTime.UtcNow);

            // Сначала активируем
            rental.Activate();
            Assert.Equal(RentalStatus.Active, rental.Status);

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleViolationException>(() => rental.Activate());
            Assert.Equal("Can only activate RESERVED rental", exception.Message);
        }

        [Fact]
        public void Return_FromActiveStatus_ChangesStatusToReturnedAndSetsReturnedOn()
        {
            // Arrange
            var rental = Rental.Reserve(Guid.NewGuid(), Guid.NewGuid(),
                new DateRange(DateOnly.MinValue, DateOnly.MaxValue),
                _testPricing, DateTime.UtcNow);

            rental.Activate();
            var returnedAt = DateTime.UtcNow;

            // Act
            rental.Return(returnedAt);

            // Assert
            Assert.Equal(RentalStatus.Returned, rental.Status);
            Assert.Equal(returnedAt, rental.ReturnedOn);
        }

        [Fact]
        public void Return_FromNonActiveStatus_ThrowsBusinessRuleViolationException()
        {
            // Arrange
            var rental = Rental.Reserve(Guid.NewGuid(), Guid.NewGuid(),
                new DateRange(DateOnly.MinValue, DateOnly.MaxValue),
                _testPricing, DateTime.UtcNow);
            // Не активируем, оставляем Reserved

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleViolationException>(() => rental.Return(DateTime.UtcNow));
            Assert.Equal("Can only return ACTIVE rental", exception.Message);
        }

        [Fact]
        public void Cancel_FromReservedStatus_ChangesStatusToCancelledAndSetsCancelledOn()
        {
            // Arrange
            var rental = Rental.Reserve(Guid.NewGuid(), Guid.NewGuid(),
                new DateRange(DateOnly.MinValue, DateOnly.MaxValue),
                _testPricing, DateTime.UtcNow);

            var cancelledAt = DateTime.UtcNow;

            // Act
            rental.Cancel(cancelledAt);

            // Assert
            Assert.Equal(RentalStatus.Cancelled, rental.Status);
            Assert.Equal(cancelledAt, rental.CancelledOn);
        }

        [Fact]
        public void Cancel_FromNonReservedStatus_ThrowsBusinessRuleViolationException()
        {
            // Arrange
            var rental = Rental.Reserve(Guid.NewGuid(), Guid.NewGuid(),
                new DateRange(DateOnly.MinValue, DateOnly.MaxValue),
                _testPricing, DateTime.UtcNow);

            rental.Activate(); // Меняем статус на Active

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleViolationException>(() => rental.Cancel(DateTime.UtcNow));
            Assert.Equal("Can only cancel RESERVED rental", exception.Message);
        }
    }
}
