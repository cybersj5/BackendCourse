using DBLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DBLayer
{
    public class RecipeContext : DbContext
    {
        public RecipeContext(DbContextOptions<RecipeContext> options) : base(options) { }
        public DbSet<Recipe> Recipes { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Recipe>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Title)
                .HasMaxLength(255)
                .IsRequired();

                entity.Property(e => e.Description)
                  .HasColumnType("text")
                  .IsRequired();

                entity.Property(e => e.CookingTime)
                      .IsRequired();

                entity.Property(e => e.Difficulty)
                      .HasDefaultValue(1);

            });
        }
    }
}
