using Microsoft.Extensions.DependencyInjection;
using TimescaleData.Application.Services;

namespace TimescaleData.Application;

/// <summary>
/// Класс расширения для регистрации служб уровня Application в DI-контейнере
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Добавляет службы обработки и запроса данных в контейнер зависимостей
    /// </summary>
    /// <param name="services">Коллекция служб</param>
    /// <returns>Коллекция служб с зарегистрированными зависимостями</returns>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICsvProcessingService, CsvProcessingService>();
        services.AddScoped<IResultsQueryService, ResultsQueryService>();

        return services;
    }
}
