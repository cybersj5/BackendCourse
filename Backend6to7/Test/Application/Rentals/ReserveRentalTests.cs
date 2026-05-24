using Application.DTOs;
using Application.Features.Rentals.Commands.ReserveRental;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Domain.Interfaces;
using Domain.Services;
using Domain.ValueObjects;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;

namespace Test.Application.Rentals
{
    public class ReserveRentalTests
    {
        private readonly Mock<IScooterRepository> _scooterRepoMock;
        private readonly Mock<IRentalRepository> _rentalRepoMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IClock> _clockMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly PricingService _pricingService;
        private readonly ReserveRentalCommandHandler _handler;

        public ReserveRentalTests()
        {
            _scooterRepoMock = new Mock<IScooterRepository>();
            _rentalRepoMock = new Mock<IRentalRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _clockMock = new Mock<IClock>();
            _mapperMock = new Mock<IMapper>();
            _pricingService = new PricingService();

            _handler = new ReserveRentalCommandHandler(
                _scooterRepoMock.Object,
                _rentalRepoMock.Object,
                _unitOfWorkMock.Object,
                _pricingService,
                _clockMock.Object,
                _mapperMock.Object
            );
        }

        [Fact]
        public async Task Handle_ValidRequest_CreatesRentalSuccessfully()
        {
            // Arrange
            var scooterId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            var startDate = DateOnly.FromDateTime(DateTime.Today);
            var endDate = startDate.AddDays(2);

            var scooter = Scooter.Create("Xiaomi M365", "SN001", ScooterCategory.City,
                new Money(500, "RUB"), new Money(3000, "RUB"), ScooterCondition.Excellent);

            var rental = Rental.Reserve(scooterId, userId,
                new DateRange(startDate, endDate),
                _pricingService.CalculatePrice(scooter, new DateRange(startDate, endDate)),
                DateTime.UtcNow);

            var rentalDto = new RentalDto
            {
                Id = rental.Id,
                ScooterId = scooterId,
                UserId = userId,
                StartDate = startDate,
                EndDate = endDate,
                TotalPrice = 1500m,
                DepositAmount = 3000m,
                Status = RentalStatus.Reserved,
                CreatedOn = rental.CreatedOn
            };

            _scooterRepoMock.Setup(r => r.GetByIdAsync(scooterId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(scooter);

            _rentalRepoMock.Setup(r => r.AddAsync(It.IsAny<Rental>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            _unitOfWorkMock.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            _mapperMock.Setup(m => m.Map<RentalDto>(It.IsAny<Rental>()))
                .Returns(rentalDto);

            var command = new ReserveRentalCommand(scooterId, userId, startDate, endDate);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(scooterId, result.ScooterId);
            Assert.Equal(userId, result.UserId);
            Assert.Equal(RentalStatus.Reserved, result.Status);
            Assert.Equal(1500m, result.TotalPrice);

            _scooterRepoMock.Verify(r => r.GetByIdAsync(scooterId, It.IsAny<CancellationToken>()), Times.Once);
            _rentalRepoMock.Verify(r => r.AddAsync(It.IsAny<Rental>(), It.IsAny<CancellationToken>()), Times.Once);
            _unitOfWorkMock.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
        [Fact]
        public async Task Handle_ScooterNotFound_ThrowsNotFoundException()
        {
            // Arrange
            var scooterId = Guid.NewGuid();
            _scooterRepoMock.Setup(r => r.GetByIdAsync(scooterId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Scooter?)null);

            var command = new ReserveRentalCommand(scooterId, Guid.NewGuid(),
                DateOnly.FromDateTime(DateTime.Today),
                DateOnly.FromDateTime(DateTime.Today.AddDays(1)));

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(() => _handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_InvalidDateRange_ThrowsBusinessRuleViolationException()
        {
            // Arrange
            var scooterId = Guid.NewGuid();
            var scooter = Scooter.Create("Test", "SN001", ScooterCategory.City,
                new Money(500), new Money(3000), ScooterCondition.Excellent);

            _scooterRepoMock.Setup(r => r.GetByIdAsync(scooterId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(scooter);

            var command = new ReserveRentalCommand(scooterId, Guid.NewGuid(),
                DateOnly.FromDateTime(DateTime.Today.AddDays(5)), // Start in future
                DateOnly.FromDateTime(DateTime.Today)); // End before start

            // Act & Assert
            await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _handler.Handle(command, CancellationToken.None));
        }

    }
}
