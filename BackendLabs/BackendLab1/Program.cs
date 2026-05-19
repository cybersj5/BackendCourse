using BackendLab1;
using BackendLab1.OData;
using BackendLab1.Services;
using DBLayer;
using DBLayer.Extensions;
using Hangfire;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.OData;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;
using System.Text.Json.Serialization;

public partial class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add Authorization

        builder.Services.AddIdentity<IdentityUser, IdentityRole>()
            .AddEntityFrameworkStores<RecipeContext>()
            .AddDefaultTokenProviders();

        // Настройка JWT (пример)
        var jwtSettings = builder.Configuration.GetSection("JwtSettings");
        var key = Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]);

        builder.Services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtSettings["Issuer"],
                ValidAudience = jwtSettings["Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(key)
            };
        });

        builder.Services.AddAuthorization(); // Включает поддержку [Authorize]

        // Add services to the container.

        builder.Services.AddControllers();

        builder.Services.AddControllers()
            .AddJsonOptions(options =>
            {
                // Игнорировать циклические ссылки (вместо выброса исключения)
                options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
            })
            .AddOData(options =>
            {
                options.EnableQueryFeatures();
                options.Count().Filter().OrderBy().Expand().Select().SetMaxTop(100);

                // 3. Регистрируем EDM-модель
                options.AddRouteComponents("api", ODataConfigurator.GetEdmModel());
            });

        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "FileUpload API", Version = "v1" });

            // 1. ОПИСАНИЕ: Говорим Swagger-у, какой тип авторизации мы используем
            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                In = ParameterLocation.Header,      // Токен будет в заголовке
                Name = "Authorization",             // Имя заголовка
                Type = SecuritySchemeType.Http,     // Тип - HTTP
                Scheme = "Bearer",                  // Схема - Bearer
                BearerFormat = "JWT",               // Формат - JWT
                Description = "Введите ваш JWT токен"
            });

            // 2. НОВЫЙ ПАТТЕРН для .NET 10 — используем делегат и OpenApiSecuritySchemeReference
            c.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>()
            });
        });

        // 1. Добавляем Hangfire
        builder.Services.AddHangfire(config => config
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseSqlServerStorage(builder.Configuration.GetConnectionString("HangfireConnection")));

        // 2. Добавляем сервер обработки задач (воркер)
        builder.Services.AddHangfireServer();

        // 3. Регистрируем HttpClient для вызова OpenRouter
        builder.Services.AddHttpClient<IOpenRouterService, OpenRouterService>();

        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

        builder.Services.AddRecipeRepos(connectionString);
        builder.Services.AddScoped<ITokenService, TokenService>();
        builder.Services.AddScoped<IRecipeGenerationService, RecipeGenerationService>();

        var app = builder.Build();

        using (var scope = app.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<RecipeContext>();
            context.Database.Migrate();
        }

        app.UseStaticFiles();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
            app.UseHangfireDashboard("/hangfire");
        }

        if (builder.Environment.IsDevelopment())
        {
            app.UseSwaggerUI(options => // UseSwaggerUI is called only in Development.
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
                options.RoutePrefix = string.Empty;
            });
        }

        app.UseHttpsRedirection();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}