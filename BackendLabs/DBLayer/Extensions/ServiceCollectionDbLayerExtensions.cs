using DBLayer.Abstractions;
using DBLayer.Repos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace DBLayer.Extensions
{
    public static class ServiceCollectionDbLayerExtensions
    {
        public static IServiceCollection AddRecipeRepos(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<RecipeContext>(options => options.UseSqlServer(connectionString));
            services.AddScoped<IRecipeRepo, RecipeRepo>();

            return services;
        }

    }
}
