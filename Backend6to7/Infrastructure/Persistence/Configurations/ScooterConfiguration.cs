using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Configurations
{
    public class ScooterConfiguration : IEntityTypeConfiguration<Scooter>
    {
        public void Configure(EntityTypeBuilder<Scooter> builder)
        {
            builder.ToTable("scooters");
            builder.HasKey(s => s.Id);

            builder.Property(s => s.ModelName).HasMaxLength(100).IsRequired();
            builder.Property(s => s.SerialNumber).HasMaxLength(50).IsRequired();
            builder.HasIndex(s => s.SerialNumber).IsUnique();

            // Enum → строка в БД
            builder.Property(s => s.Category).HasConversion<string>().IsRequired();
            builder.Property(s => s.Condition).HasConversion<string>().IsRequired();

            // Value Object: Money
            builder.ComplexProperty(s => s.DailyRate, mb =>
            {
                mb.Property(m => m.Amount).HasColumnName("daily_rate_amount").HasPrecision(18, 2).IsRequired();
                mb.Property(m => m.Currency).HasColumnName("daily_rate_currency").HasMaxLength(3).IsRequired();
            });

            builder.ComplexProperty(s => s.Deposit, mb =>
            {
                mb.Property(m => m.Amount).HasColumnName("deposit_amount").HasPrecision(18, 2).IsRequired();
                mb.Property(m => m.Currency).HasColumnName("deposit_currency").HasMaxLength(3).IsRequired();
            });
        }
    }
}
