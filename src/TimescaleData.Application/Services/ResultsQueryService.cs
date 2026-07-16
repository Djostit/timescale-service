using TimescaleData.Application.DTOs;
using TimescaleData.Infrastructure.Repositories;

namespace TimescaleData.Application.Services;

/// <summary>
/// Служба для запроса результатов и значений из репозиториев
/// </summary>
public class ResultsQueryService(
    IResultsRepository resultsRepository,
    IValuesRepository valuesRepository) : IResultsQueryService
{
    /// <summary>
    /// Получает список результатов с применением фильтров
    /// </summary>
    /// <param name="filter">Параметры фильтрации</param>
    /// <param name="ct">Токен отмены операции</param>
    /// <returns>Список подходящих объектов передачи данных результатов</returns>
    public async Task<List<ResultDto>> GetResults(ResultFilterDto filter, CancellationToken ct = default)
    {
        var results = await resultsRepository.Query(
            fileName: filter.FileName,
            minDate: filter.MinDate,
            maxDate: filter.MaxDate,
            minAverageValue: filter.MinAverageValue,
            maxAverageValue: filter.MaxAverageValue,
            minAverageExecutionTime: filter.MinAverageExecutionTime,
            maxAverageExecutionTime: filter.MaxAverageExecutionTime,
            ct: ct);

        return [.. results.Select(r => new ResultDto
        {
            Id = r.Id,
            FileName = r.FileName,
            TimeDeltaSeconds = r.TimeDeltaSeconds,
            MinDate = r.MinDate,
            AverageExecutionTime = r.AverageExecutionTime,
            AverageValue = r.AverageValue,
            MedianValue = r.MedianValue,
            MaxValue = r.MaxValue,
            MinValue = r.MinValue
        })];
    }

    /// <summary>
    /// Получает последние N записей со значениями для конкретного файла
    /// </summary>
    /// <param name="fileName">Имя файла CSV</param>
    /// <param name="count">Максимальное количество возвращаемых записей</param>
    /// <param name="ct">Токен отмены операции</param>
    /// <returns>Список подходящих объектов передачи данных записей</returns>
    public async Task<List<ValueRecordDto>> GetLastValues(string fileName, int count = 10, CancellationToken ct = default)
    {
        var values = await valuesRepository.GetLastByFileName(fileName, count, ct);

        return [.. values.Select(v => new ValueRecordDto
        {
            Id = v.Id,
            FileName = v.FileName,
            Date = v.Date,
            ExecutionTime = v.ExecutionTime,
            Value = v.Value
        })];
    }

    /// <summary>
    /// Получает единичный агрегированный результат для файла по его имени
    /// </summary>
    /// <param name="fileName">Имя файла CSV</param>
    /// <param name="ct">Токен отмены операции</param>
    /// <returns>Объект передачи данных результата или null, если не найден</returns>
    public async Task<ResultDto?> GetResultByFileName(string fileName, CancellationToken ct = default)
    {
        var result = await resultsRepository.GetByFileName(fileName, ct);
        if (result == null)
            return null;

        return new ResultDto
        {
            Id = result.Id,
            FileName = result.FileName,
            TimeDeltaSeconds = result.TimeDeltaSeconds,
            MinDate = result.MinDate,
            AverageExecutionTime = result.AverageExecutionTime,
            AverageValue = result.AverageValue,
            MedianValue = result.MedianValue,
            MaxValue = result.MaxValue,
            MinValue = result.MinValue
        };
    }
}
