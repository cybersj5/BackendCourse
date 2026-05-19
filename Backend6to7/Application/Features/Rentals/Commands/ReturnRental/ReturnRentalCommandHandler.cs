using Application.DTOs;
using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Rentals.Commands.ReturnRental
{
    public class ReturnRentalCommandHandler
    {
        private readonly IRentalRepository _rentalRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IClock _clock;
        private readonly IMapper _mapper;

        public ReturnRentalCommandHandler(
            IRentalRepository rentalRepo, 
            IUnitOfWork unitOfWork, 
            IClock clock, 
            IMapper mapper)
        {
            _rentalRepo = rentalRepo; 
            _unitOfWork = unitOfWork; 
            _clock = clock; 
            _mapper = mapper;
        }

        public async Task<RentalDto> Handle(ReturnRentalCommand cmd, CancellationToken ct)
        {
            var rental = await _rentalRepo.GetByIdAsync(cmd.RentalId, ct)
                ?? throw new NotFoundException(nameof(Rental), cmd.RentalId);

            rental.Return(_clock.UtcNow);
            _rentalRepo.Update(rental);
            await _unitOfWork.CommitAsync(ct);

            return _mapper.Map<RentalDto>(rental);
        }
    }
}
