using System.Reflection;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using MongoDB.Bson;
using MongoDB.Driver;
using SportStyle.Reviews.API;
using SportStyle.Reviews.Application.Behaviors;
using SportStyle.Reviews.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// 1. Aspire Defaults
builder.AddServiceDefaults();

// --- ВИПРАВЛЕНО ТУТ ---

// Отримуємо рядок підключення від Aspire (ім'я ресурсу в AppHost було "ReviewsDb")
var connectionString = builder.Configuration.GetConnectionString("ReviewsDb");

// Якщо Aspire ще не підняв базу або щось пішло не так
if (string.IsNullOrWhiteSpace(connectionString))
{
    // Тимчасовий фолбек для локального запуску без Aspire (якщо треба)
    connectionString = "mongodb://localhost:27017"; 
}

// Налаштовуємо твій клас налаштувань вручну, передаючи туди рядок від Aspire
builder.Services.Configure<MongoSettings>(options =>
{
    options.ConnectionString = connectionString;
    options.DatabaseName = "ReviewsDb"; // Ім'я бази даних
});

// Реєструємо клієнт Mongo як Singleton (це Best Practice)
builder.Services.AddSingleton<IMongoClient>(sp => 
    new MongoClient(connectionString));

// -----------------------

// 3. Сервіси
builder.Services.AddSingleton<ReviewRepository>();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// --- LAB 7: Health Check ---

builder.Services.AddHealthChecks()
    .AddCheck("mongodb", () => 
    {
        try
        {
            // Використовуємо той самий connectionString
            var settings = MongoClientSettings.FromConnectionString(connectionString);
            settings.ServerSelectionTimeout = TimeSpan.FromSeconds(3); 
            
            var client = new MongoClient(settings);
            
            // Робимо пінг
            client.GetDatabase("admin").RunCommand((Command<BsonDocument>)"{ping:1}");
            
            return HealthCheckResult.Healthy("MongoDB is OK");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("MongoDB connection failed: " + ex.Message);
        }
    }, tags: new[] { "ready", "live" });

// ----------------------------------------------------

var app = builder.Build();

app.MapDefaultEndpoints();

app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();