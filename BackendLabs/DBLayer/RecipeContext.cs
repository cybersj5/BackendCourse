using DBLayer.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DBLayer
{
    public class RecipeContext : IdentityDbContext<IdentityUser>
    {
        public RecipeContext(DbContextOptions<RecipeContext> options) : base(options) { }
        public DbSet<Recipe> Recipes { get; set; }
        public DbSet<Cuisine> Cuisines { get; set; }
        public DbSet<Allergen> Allergens { get; set; }
        public DbSet<Ingredient> Ingredients { get; set; }
        public DbSet<RecipeAllergen> RecipeAllergens { get; set; }
        public DbSet<RecipeIngredient> RecipeIngredients { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Recipe>(entity =>
            {
                entity.HasKey(e => e.Id);

                // Настройка связи
                entity.HasOne(r => r.Author)
                      .WithMany() // У IdentityUser нет навигационного свойства Recipes по умолчанию, поэтому оставляем пустым или добавляем кастомного юзера
                      .HasForeignKey(r => r.AuthorId)
                      .OnDelete(DeleteBehavior.Restrict); // Чтобы не удалять рецепты при удалении аккаунта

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

                entity.HasOne(r => r.Cuisine)
                  .WithMany(c => c!.Recipes)
                  .HasForeignKey(r => r.CuisineId)
                  .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Cuisine>(entity =>
            {
                entity.HasIndex(c => c.Name).IsUnique();
            });

            modelBuilder.Entity<Allergen>(entity =>
            {
                entity.HasIndex(a => a.Name).IsUnique();
            });

            modelBuilder.Entity<Ingredient>(entity =>
            {
                entity.HasIndex(i => i.Name).IsUnique();
            });
            
            modelBuilder.Entity<RecipeAllergen>(entity =>
            {
                entity.HasKey(ra => new { ra.RecipeId, ra.AllergenId });

                entity.HasOne(ra => ra.Recipe)
                      .WithMany(r => r!.RecipeAllergens)
                      .HasForeignKey(ra => ra.RecipeId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(ra => ra.Allergen)
                      .WithMany(a => a!.RecipeAllergens)
                      .HasForeignKey(ra => ra.AllergenId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<RecipeIngredient>(entity =>
            {
                entity.HasKey(ri => ri.Id);

                entity.HasOne(ri => ri.Recipe)
                      .WithMany(r => r!.RecipeIngredients)
                      .HasForeignKey(ri => ri.RecipeId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(ri => ri.Ingredient)
                      .WithMany(i => i!.RecipeIngredients)
                      .HasForeignKey(ri => ri.IngredientId)
                      .OnDelete(DeleteBehavior.Restrict); // чтобы не удалить ингредиент, если он в рецептах

                // Конвертация enum в int в БД
                entity.Property(ri => ri.Measurement)
                      .HasConversion<int>()
                      .IsRequired();
            });
        }
    }
}
