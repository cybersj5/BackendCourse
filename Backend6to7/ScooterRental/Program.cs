using Application;
using Domain.Exceptions;
using Infrastructure;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddControllers();


// 🌐 2. Настройка Swagger (актуально для .NET 8/9/10)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Scooter Rental API", Version = "v1" });

    // 1️⃣ Определение схемы безопасности
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        Description = "Введите ваш JWT токен"
    });

    // 2️⃣ Применение схемы (делегат + OpenApiSecuritySchemeReference)
    c.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>()
    });
});



// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();



// 🗄️ 3. Авто-миграция базы данных (НОВЫЙ БЛОК)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();

        // Проверяем, есть ли неприменённые миграции
        var pendingMigrations = context.Database.GetPendingMigrations();

        if (pendingMigrations.Any())
        {
            Console.WriteLine($"🔄 Найдено миграций: {string.Join(", ", pendingMigrations)}. Применяю...");
        }

        // Применяем миграции (создаёт БД и обновляет схему)
        context.Database.Migrate();

        Console.WriteLine("✅ База данных обновлена успешно.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Ошибка при обновлении БД: {ex.Message}");
        // В продакшене здесь можно отправить алерт или записать в лог
        throw; // Останавливаем запуск, если БД не готова
    }
}


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

// 🌍 4. Глобальная обработка бизнес-ошибок
app.UseExceptionHandler(exceptionApp =>
{
    exceptionApp.Run(async context =>
    {
        var feature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>();
        if (feature?.Error is BusinessException be)
        {
            context.Response.StatusCode = be switch { NotFoundException => 404, _ => 400 };
            await context.Response.WriteAsJsonAsync(new { error = be.Message });
        }
        else
        {
            context.Response.StatusCode = 500;
            await context.Response.WriteAsJsonAsync(new { error = "Internal Server Error" });
        }
    });
});

app.MapControllers();

app.Run();
