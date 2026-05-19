using Application.DTOs;
using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Rentals.Queries.GetRental
{
    public class GetRentalQueryHandler
    {
        private readonly IRentalRepository _rentalRepo;
        private readonly IMapper _mapper;

        public GetRentalQueryHandler(IRentalRepository rentalRepo, IMapper mapper)
        {
            _rentalRepo = rentalRepo; _mapper = mapper;
        }

        public async Task<RentalDto> Handle(GetRentalQuery query, CancellationToken ct)
        {
            var rental = await _rentalRepo.GetByIdAsync(query.RentalId, ct)
                ?? throw new NotFoundException(nameof(Rental), query.RentalId);

            return _mapper.Map<RentalDto>(rental);
        }
    }
}
