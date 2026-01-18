using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Serilog;
using SportStyle.Catalog.Data;
using SportStyle.Catalog.Interfaces;
using SportStyle.Catalog.Mappings;
using SportStyle.Catalog.Middleware;
using SportStyle.Catalog.Repositories;

var builder = WebApplication.CreateBuilder(args);

// --- Aspire Defaults ---
builder.AddServiceDefaults();
// -----------------------

// 1. Serilog Setup
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();
builder.Host.UseSerilog();

// 2. DB Context (MySQL) - ВИПРАВЛЕНО ТУТ 👇
var connectionString = builder.Configuration.GetConnectionString("CatalogDb");

builder.Services.AddDbContext<CatalogDbContext>(options =>
    options.UseMySql(connectionString, 
        new MySqlServerVersion(new Version(8, 0, 23)), // Версія сервера
        // Додаємо налаштування стійкості (Resilience)
        mysqlOptions => 
        {
            mysqlOptions.EnableRetryOnFailure(
                maxRetryCount: 10,                      // Пробувати 10 разів
                maxRetryDelay: TimeSpan.FromSeconds(5), // Чекати по 5 секунд
                errorNumbersToAdd: null);
        }
    ));

// Додаємо перевірку MySQL
builder.Services.AddHealthChecks()
    .AddMySql(connectionString!); // Краще брати змінну connectionString, щоб точно співпадало

// 3. Services DI
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddAutoMapper(typeof(MappingProfile));
builder.Services.AddValidatorsFromAssemblyContaining<Program>(); 

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 4. Global Error Handling
app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// 5. Apply Migrations & Seed on Startup
// Тепер, завдяки EnableRetryOnFailure, цей блок не впаде, а буде чекати базу
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
    try 
    {
        await context.Database.MigrateAsync(); 
    }
    catch (Exception ex)
    {
        // Логуємо помилку, якщо навіть після 10 спроб не вийшло (щоб бачити в Dashboard)
        Log.Error(ex, "An error occurred while migrating the database used on context {DbContextName}", typeof(CatalogDbContext).Name);
        throw; // Прокидаємо далі, щоб контейнер перезапустився
    }
}

app.Run();