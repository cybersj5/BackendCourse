using Application.DTOs;
using AutoMapper;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Rental, RentalDto>()
                .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => src.Period.Start))
                .ForMember(dest => dest.EndDate, opt => opt.MapFrom(src => src.Period.End))
                .ForMember(dest => dest.TotalPrice, opt => opt.MapFrom(src => src.TotalPrice.Amount))
                .ForMember(dest => dest.DepositAmount, opt => opt.MapFrom(src => src.DepositAmount.Amount));
        }
    }
}
