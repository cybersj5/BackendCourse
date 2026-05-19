using Application.DTOs;
using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Rentals.Commands.ActivateRental
{
    public class ActivateRentalCommandHandler
    {
        private readonly IRentalRepository _rentalRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ActivateRentalCommandHandler(
            IRentalRepository rentalRepo, 
            IUnitOfWork unitOfWork, 
            IMapper mapper)
        {
            _rentalRepo = rentalRepo;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<RentalDto> Handle(ActivateRentalCommand cmd, CancellationToken ct)
        {
            var rental = await _rentalRepo.GetByIdAsync(cmd.RentalId, ct)
                ?? throw new NotFoundException(nameof(Rental), cmd.RentalId);

            rental.Activate();
            _rentalRepo.Update(rental);
            await _unitOfWork.CommitAsync(ct);

            return _mapper.Map<RentalDto>(rental);
        }
    }
}
