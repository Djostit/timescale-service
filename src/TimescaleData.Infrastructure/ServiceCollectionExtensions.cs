using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TimescaleData.Infrastructure.Data;
using TimescaleData.Infrastructure.Repositories;

namespace TimescaleData.Infrastructure;

/// <summary>
/// Класс расширения для регистрации зависимостей уровня Infrastructure в DI-контейнере
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Регистрирует контекст базы данных PostgreSQL и репозитории для работы с данными
    /// </summary>
    /// <param name="services">Коллекция служб</param>
    /// <param name="connectionString">Строка подключения к базе данных</param>
    /// <returns>Коллекция служб с зарегистрированными зависимостями</returns>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IValuesRepository, ValuesRepository>();
        services.AddScoped<IResultsRepository, ResultsRepository>();

        return services;
    }
}
