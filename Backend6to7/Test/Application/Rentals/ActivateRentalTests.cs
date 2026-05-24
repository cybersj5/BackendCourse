using Application.DTOs;
using Application.Features.Rentals.Commands.ActivateRental;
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
    public class ActivateRentalTests
    {
        private readonly Mock<IRentalRepository> _rentalRepoMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly ActivateRentalCommandHandler _handler;

        public ActivateRentalTests()
        {
            _rentalRepoMock = new Mock<IRentalRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _mapperMock = new Mock<IMapper>();

            _handler = new ActivateRentalCommandHandler(
                _rentalRepoMock.Object,
                _unitOfWorkMock.Object,
                _mapperMock.Object
            );
        }

        [Fact]
        public async Task Handle_ValidRentalId_ActivatesRentalSuccessfully()
        {
            // Arrange
            var rentalId = Guid.NewGuid();
            var pricing = new PricingDetails(
                new Money(1000), new Money(200), new Money(1200), new Money(3000));

            var rental = Rental.Reserve(Guid.NewGuid(), Guid.NewGuid(),
                new DateRange(DateOnly.MinValue, DateOnly.MaxValue),
                pricing, DateTime.UtcNow);

            var rentalDto = new RentalDto
            {
                Id = rentalId,
                Status = RentalStatus.Active,
                CreatedOn = rental.CreatedOn
            };

            _rentalRepoMock.Setup(r => r.GetByIdAsync(rentalId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(rental);

            _unitOfWorkMock.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            _mapperMock.Setup(m => m.Map<RentalDto>(rental))
                .Returns(rentalDto);

            var command = new ActivateRentalCommand(rentalId);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(RentalStatus.Active, result.Status);
            _rentalRepoMock.Verify(r => r.Update(rental), Times.Once);
            _unitOfWorkMock.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Handle_RentalNotFound_ThrowsNotFoundException()
        {
            // Arrange
            var rentalId = Guid.NewGuid();
            _rentalRepoMock.Setup(r => r.GetByIdAsync(rentalId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Rental?)null);

            var command = new ActivateRentalCommand(rentalId);

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(() => _handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_AlreadyActivatedRental_ThrowsBusinessRuleViolationException()
        {
            // Arrange
            var rentalId = Guid.NewGuid();
            var pricing = new PricingDetails(
                new Money(1000), new Money(200), new Money(1200), new Money(3000));

            var rental = Rental.Reserve(Guid.NewGuid(), Guid.NewGuid(),
                new DateRange(DateOnly.MinValue, DateOnly.MaxValue),
                pricing, DateTime.UtcNow);

            rental.Activate(); // Сразу активируем

            _rentalRepoMock.Setup(r => r.GetByIdAsync(rentalId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(rental);

            var command = new ActivateRentalCommand(rentalId);

            // Act & Assert
            await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _handler.Handle(command, CancellationToken.None));
        }
    }
}
