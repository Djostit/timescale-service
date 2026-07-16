using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using TimescaleData.Api.Endpoints;
using TimescaleData.Application;
using TimescaleData.Infrastructure;
using TimescaleData.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;

services.AddInfrastructure(builder.Configuration.GetConnectionString("PostgreSQL")
    ?? throw new InvalidOperationException("Строка подключения 'PostgreSQL' не найдена"));
services.AddApplication();

services.AddEndpointsApiExplorer();
services.AddAuthorization();
services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "TimescaleData API",
        Version = "v1",
        Description = File.Exists("README.md") ? File.ReadAllText("README.md") : default
    });
});

var app = builder.Build();

// Автоприменение миграций базы данных при старте
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.UseSwagger(x => x.RouteTemplate = "/openapi/{documentName}.json");
app.MapScalarApiReference("/docs", x =>
{
    x.Theme = ScalarTheme.Kepler;
    x.HideClientButton = true;
    x.OpenApiRoutePattern = "/openapi/v1.json";
});

app.UseAuthorization();
app.MapApiEndpoints();

app.Run();

/// <summary>
/// Класс программы, сделанный доступным для интеграционных тестов
/// </summary>
public partial class Program { }
