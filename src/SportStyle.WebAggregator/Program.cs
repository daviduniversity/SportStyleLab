using SportStyle.WebAggregator.Models;
using SportStyle.WebAggregator.Services;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Хендлер для ігнорування SSL помилок (залишаємо!)
var dangerousHandler = new HttpClientHandler
{
    ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true
};

builder.Services.AddHttpClient<CatalogClient>(client => 
    client.BaseAddress = new Uri("https://catalog")) // Логічне ім'я
    .ConfigurePrimaryHttpMessageHandler(() => dangerousHandler);

builder.Services.AddHttpClient<ReviewsClient>(client => 
    client.BaseAddress = new Uri("https://reviews")) // Логічне ім'я
    .ConfigurePrimaryHttpMessageHandler(() => dangerousHandler);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();

// lab5: Service-to-Service HTTP викики 
//Комунікація між мікросервісами через HTTP.


// Я не використовую IP-адреси або порти (localhost:5001). Я використовую логічні імена (https://catalog). 
// Бібліотека Microsoft.Extensions.ServiceDiscovery автоматично знаходить потрібний сервіс 
// і підставляє його реальну адресу.