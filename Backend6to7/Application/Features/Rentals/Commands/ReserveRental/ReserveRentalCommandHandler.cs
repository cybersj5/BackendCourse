using Application.DTOs;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Domain.Interfaces;
using Domain.Services;
using Domain.ValueObjects;

namespace Application.Features.Rentals.Commands.ReserveRental
{
    public class ReserveRentalCommandHandler
    {
        private readonly IScooterRepository _scooterRepo;
        private readonly IRentalRepository _rentalRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly PricingService _pricingService;
        private readonly IClock _clock;
        private readonly IMapper _mapper;
        public ReserveRentalCommandHandler(
            IScooterRepository scooterRepo,
            IRentalRepository rentalRepo,
            IUnitOfWork unitOfWork,
            PricingService pricingService,
            IClock clock,
            IMapper mapper)
        {
            _scooterRepo = scooterRepo;
            _rentalRepo = rentalRepo;
            _unitOfWork = unitOfWork;
            _pricingService = pricingService;
            _clock = clock;
            _mapper = mapper;
        }

        public async Task<RentalDto> Handle(ReserveRentalCommand cmd, CancellationToken ct)
        {
            var scooter = await _scooterRepo.GetByIdAsync(cmd.ScooterId, ct)
                ?? throw new NotFoundException(nameof(Scooter), cmd.ScooterId);

            var period = new DateRange(cmd.StartDate, cmd.EndDate);
            if (!period.IsValid())
                throw new BusinessRuleViolationException("End date must be greater than or equal to start date.");

            var blockingStatuses = new[] { RentalStatus.Reserved, RentalStatus.Active };
            if (await _rentalRepo.HasOverlappingAsync(scooter.Id, period, blockingStatuses, ct: ct))
                throw new BusinessRuleViolationException("Scooter is already rented for the selected period.");

            var pricing = _pricingService.CalculatePrice(scooter, period);
            var rental = Rental.Reserve(scooter.Id, cmd.UserId, period, pricing, _clock.UtcNow);

            await _rentalRepo.AddAsync(rental, ct);
            await _unitOfWork.CommitAsync(ct);

            return _mapper.Map<RentalDto>(rental);
        }
    }
}
