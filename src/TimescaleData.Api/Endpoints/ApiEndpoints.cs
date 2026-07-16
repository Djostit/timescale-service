using TimescaleData.Application.DTOs;
using TimescaleData.Application.Services;

namespace TimescaleData.Api.Endpoints;

/// <summary>
/// Класс для регистрации конечных точек Minimal API приложения
/// </summary>
public static class ApiEndpoints
{
    /// <summary>
    /// Регистрирует все конечные точки API
    /// </summary>
    /// <param name="app">Построитель маршрутов эндпоинтов</param>
    public static void MapApiEndpoints(this IEndpointRouteBuilder app)
    {
        // Загрузка файла CSV
        app.MapPost("api/files", async (IFormFile file, ICsvProcessingService csvProcessingService, CancellationToken ct) =>
        {
            if (file is null || file.Length == 0)
                return Results.BadRequest(new { Error = "Файл пуст или не предоставлен" });

            try
            {
                var result = await csvProcessingService.ProcessFile(file, ct);
                return Results.CreatedAtRoute(
                    routeName: "GetResult",
                    routeValues: new { fileName = result.FileName },
                    value: result);
            }
            catch (ValidationException ex)
            {
                return Results.BadRequest(new { Errors = ex.Errors });
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { Error = ex.Message });
            }
        })
        .DisableAntiforgery()
        .Accepts<IFormFile>("multipart/form-data")
        .Produces<UploadResultDto>(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status400BadRequest)
        .WithSummary("Загрузить файл CSV")
        .WithDescription("Принимает CSV файл, валидирует данные, сохраняет значения и возвращает агрегированные результаты");

        // Получение последних 10 записей со значениями для конкретного файла
        app.MapGet("api/files/{fileName}/values", async (string fileName, IResultsQueryService resultsQueryService, CancellationToken ct) =>
        {
            var values = await resultsQueryService.GetLastValues(fileName, 10, ct);

            if (values.Count == 0)
                return Results.NotFound(new { Error = $"Записи для файла '{fileName}' не найдены" });

            return Results.Ok(values);
        })
        .Produces<List<ValueRecordDto>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .WithSummary("Получить последние записи файла")
        .WithDescription("Получает последние 10 записей со значениями для указанного CSV файла, отсортированные по убыванию даты");

        // Удаление файла и его данных
        app.MapDelete("api/files/{fileName}", async (string fileName, ICsvProcessingService csvProcessingService, CancellationToken ct) =>
        {
            var deleted = await csvProcessingService.DeleteFile(fileName, ct);
            if (!deleted)
                return Results.NotFound(new { Error = $"Файл '{fileName}' не найден" });

            return Results.NoContent();
        })
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status404NotFound)
        .WithSummary("Удалить данные файла")
        .WithDescription("Удаляет агрегированный результат и все связанные записи значений для указанного файла");

        // Получение агрегированных результатов по фильтрам
        app.MapGet("api/results", async ([AsParameters] ResultFilterDto filter, IResultsQueryService resultsQueryService, CancellationToken ct) =>
        {
            var results = await resultsQueryService.GetResults(filter, ct);
            return Results.Ok(results);
        })
        .Produces<List<ResultDto>>(StatusCodes.Status200OK)
        .WithSummary("Запросить результаты с фильтрацией")
        .WithDescription("Получает список агрегированных результатов, соответствующих заданным критериям фильтрации");

        // Получение единичного агрегированного результата для конкретного файла по его имени
        app.MapGet("api/results/{fileName}", async (string fileName, IResultsQueryService resultsQueryService, CancellationToken ct) =>
        {
            var result = await resultsQueryService.GetResultByFileName(fileName, ct);
            if (result is null)
                return Results.NotFound(new { Error = $"Результаты для файла '{fileName}' не найдены" });

            return Results.Ok(result);
        })
        .WithName("GetResult")
        .Produces<ResultDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .WithSummary("Получить результаты агрегации файла")
        .WithDescription("Возвращает агрегированные показатели (средние значения, медиану, дельту времени и т.д.) для указанного файла");
    }
}
