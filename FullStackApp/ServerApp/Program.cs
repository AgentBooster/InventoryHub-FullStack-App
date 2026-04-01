var builder = WebApplication.CreateBuilder(args);

// Configuración de CORS para resolver problemas de conexión (Actividad 2)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Implementación de caché en el back-end para optimizar recursos (Actividad 4)
builder.Services.AddOutputCache();

var app = builder.Build();

app.UseCors("AllowAll");
app.UseOutputCache();

// Endpoint con respuesta JSON estructurada y anidada (Actividad 3)
// Y con Output Caching para optimización
app.MapGet("/api/productlist", () =>
{
    return new[]
    {
        new
        {
            id = 1,
            name = "Portátil",
            price = 1200.50,
            stock = 25,
            category = new { id = 101, name = "Electrónica" }
        },
        new
        {
            id = 2,
            name = "Auriculares",
            price = 50.00,
            stock = 100,
            category = new { id = 102, name = "Accesorios" }
        }
    };
}).CacheOutput(p => p.Expire(TimeSpan.FromMinutes(5)));

app.Run();
