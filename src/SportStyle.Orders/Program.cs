using SportStyle.Orders.Interfaces;
using SportStyle.Orders.Repositories;
using SportStyle.Orders.Services;

var builder = WebApplication.CreateBuilder(args);

// --- ДОДАТИ ЦЕЙ РЯДОК ---
builder.AddServiceDefaults(); 
// -----------------------

// Реєструємо UnitOfWork як Scoped (один на HTTP запит)
// Це гарантує, що Connection і Transaction живуть протягом одного запиту
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Реєструємо Сервіси
builder.Services.AddScoped<OrderService>();
// Зареєструйте клас метрик
builder.Services.AddSingleton<SportStyle.Orders.Metrics.OrderMetrics>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); // Вимога: Swagger

builder.Services.AddOpenTelemetry()
    .WithMetrics(metrics => metrics.AddMeter("SportStyle.Orders")); // Ім'я з константи MeterName

// Додаємо перевірку MS SQL
builder.Services.AddHealthChecks()
    .AddSqlServer(builder.Configuration.GetConnectionString("OrdersDb")!);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();