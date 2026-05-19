using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Configurations
{
    public class RentalConfiguration : IEntityTypeConfiguration<Rental>
    {
        public void Configure(EntityTypeBuilder<Rental> builder)
        {
            builder.ToTable("rentals");
            builder.HasKey(r => r.Id);

            builder.Property(r => r.Status).HasConversion<string>().IsRequired();

            // Value Object: DateRange
            builder.ComplexProperty(r => r.Period, pb =>
            {
                pb.Property(p => p.Start).HasColumnName("period_start").IsRequired();
                pb.Property(p => p.End).HasColumnName("period_end").IsRequired();
            });

            // Value Objects: Money (3 поля)
            builder.ComplexProperty(r => r.TotalPrice, mb =>
            {
                mb.Property(m => m.Amount).HasColumnName("total_price_amount").HasPrecision(18, 2).IsRequired();
                mb.Property(m => m.Currency).HasColumnName("total_price_currency").HasMaxLength(3).IsRequired();
            });

            builder.ComplexProperty(r => r.PriceForPeriod, mb =>
            {
                mb.Property(m => m.Amount).HasColumnName("price_for_period_amount").HasPrecision(18, 2).IsRequired();
                mb.Property(m => m.Currency).HasColumnName("price_for_period_currency").HasMaxLength(3).IsRequired();
            });

            builder.ComplexProperty(r => r.DepositAmount, mb =>
            {
                mb.Property(m => m.Amount).HasColumnName("deposit_amount").HasPrecision(18, 2).IsRequired();
                mb.Property(m => m.Currency).HasColumnName("deposit_currency").HasMaxLength(3).IsRequired();
            });

            // Индекс для быстрой проверки доступности
            builder.HasIndex(r => new { r.ScooterId, r.Status }).HasDatabaseName("ix_rentals_scooter_status");
        }
    }
}
