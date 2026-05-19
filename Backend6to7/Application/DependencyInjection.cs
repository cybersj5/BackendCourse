using Application.Features.Rentals.Commands.ActivateRental;
using Application.Features.Rentals.Commands.CancelRental;
using Application.Features.Rentals.Commands.ReserveRental;
using Application.Features.Rentals.Commands.ReturnRental;
using Application.Features.Rentals.Queries.GetRental;
using Application.Mapping;
using Domain.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // 🗺️ AutoMapper
            services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());

            // 🧠 Доменные сервисы
            services.AddScoped<PricingService>();

            // ⚙️ Use-case handlers
            services.AddScoped<ReserveRentalCommandHandler>();
            services.AddScoped<ActivateRentalCommandHandler>();
            services.AddScoped<ReturnRentalCommandHandler>();
            services.AddScoped<CancelRentalCommandHandler>();
            services.AddScoped<GetRentalQueryHandler>();

            return services;
        }
    }
}
