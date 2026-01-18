var builder = DistributedApplication.CreateBuilder(args);

// --- 1. ІНФРАСТРУКТУРА (Бази даних) ---
// Aspire підніме ці контейнери автоматично!

// MySQL для Каталогу (ім'я ресурсу "catalogdb" має співпадати з ConnectionString name)
var catalogDb = builder.AddMySql("mysql")
                       .AddDatabase("CatalogDb"); 

// Mongo для Відгуків
var mongo = builder.AddMongoDB("mongo")
                   .AddDatabase("ReviewsDb");

// SQL Server для Замовлень
var sql = builder.AddSqlServer("sql")
                 .AddDatabase("OrdersDb");


// --- 2. СЕРВІСИ (Проєкти) ---

// Каталог + посилання на MySQL
var catalog = builder.AddProject<Projects.SportStyle_Catalog>("catalog")
    .WithReference(catalogDb) // <--- Магія! Aspire сам передасть паролі і порти
    .WithExternalHttpEndpoints();

// Відгуки + посилання на Mongo
var reviews = builder.AddProject<Projects.SportStyle_Reviews>("reviews")
    .WithReference(mongo)
    .WithExternalHttpEndpoints();

// Замовлення + посилання на SQL Server
var orders = builder.AddProject<Projects.SportStyle_Orders>("orders")
    .WithReference(sql)
    .WithExternalHttpEndpoints();

// Агрегатор (знає про інші сервіси)
builder.AddProject<Projects.SportStyle_WebAggregator>("aggregator")
    .WithReference(catalog)
    .WithReference(reviews)
    .WithReference(orders) // Агрегатор може хотіти знати і про замовлення
    .WithExternalHttpEndpoints();

builder.Build().Run();