using Microsoft.EntityFrameworkCore;
using TimescaleData.Domain.Entities;
using TimescaleData.Infrastructure.Data;

namespace TimescaleData.Infrastructure.Repositories;

/// <summary>
/// Репозиторий для работы с результатами в базе данных
/// </summary>
public class ResultsRepository(AppDbContext context) : IResultsRepository
{
    /// <summary>
    /// Возвращает результат по имени файла или null, если ничего не найдено
    /// </summary>
    /// <param name="fileName">Имя файла CSV</param>
    /// <param name="ct">Токен отмены операции</param>
    /// <returns>Результат или null</returns>
    public async Task<Result?> GetByFileName(string fileName, CancellationToken ct = default)
    {
        return await context.Results
            .FirstOrDefaultAsync(r => r.FileName == fileName, ct);
    }

    /// <summary>
    /// Добавляет новый результат в базу данных
    /// </summary>
    /// <param name="result">Сущность результата</param>
    /// <param name="ct">Токен отмены операции</param>
    public async Task Add(Result result, CancellationToken ct = default)
    {
        await context.Results.AddAsync(result, ct);
    }

    /// <summary>
    /// Обновляет существующий результат
    /// </summary>
    /// <param name="result">Сущность результата с изменениями</param>
    public void Update(Result result)
    {
        context.Results.Update(result);
    }

    /// <summary>
    /// Удаляет результат
    /// </summary>
    /// <param name="result">Сущность удаляемого результата</param>
    public void Remove(Result result)
    {
        context.Results.Remove(result);
    }

    /// <summary>
    /// Выполняет поиск результатов с фильтрацией
    /// </summary>
    /// <param name="fileName">Точное имя файла</param>
    /// <param name="minDate">Минимальное время первой операции</param>
    /// <param name="maxDate">Максимальное время первой операции</param>
    /// <param name="minAverageValue">Минимальное среднее значение</param>
    /// <param name="maxAverageValue">Максимальное среднее значение</param>
    /// <param name="minAverageExecutionTime">Минимальное среднее время выполнения</param>
    /// <param name="maxAverageExecutionTime">Максимальное среднее время выполнения</param>
    /// <param name="ct">Токен отмены операции</param>
    /// <returns>Список результатов, подходящих под критерии</returns>
    public async Task<List<Result>> Query(
        string? fileName = null,
        DateTime? minDate = null,
        DateTime? maxDate = null,
        double? minAverageValue = null,
        double? maxAverageValue = null,
        double? minAverageExecutionTime = null,
        double? maxAverageExecutionTime = null,
        CancellationToken ct = default)
    {
        var query = context.Results.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(fileName))
            query = query.Where(r => r.FileName == fileName);

        if (minDate.HasValue)
            query = query.Where(r => r.MinDate >= minDate.Value);

        if (maxDate.HasValue)
            query = query.Where(r => r.MinDate <= maxDate.Value);

        if (minAverageValue.HasValue)
            query = query.Where(r => r.AverageValue >= minAverageValue.Value);

        if (maxAverageValue.HasValue)
            query = query.Where(r => r.AverageValue <= maxAverageValue.Value);

        if (minAverageExecutionTime.HasValue)
            query = query.Where(r => r.AverageExecutionTime >= minAverageExecutionTime.Value);

        if (maxAverageExecutionTime.HasValue)
            query = query.Where(r => r.AverageExecutionTime <= maxAverageExecutionTime.Value);

        return await query.OrderByDescending(r => r.MinDate).ToListAsync(ct);
    }

    /// <summary>
    /// Проверяет, существуют ли записи для указанного имени файла
    /// </summary>
    /// <param name="fileName">Имя файла</param>
    /// <param name="ct">Токен отмены операции</param>
    /// <returns>True, если файл существует; иначе false</returns>
    public async Task<bool> ExistsByFileName(string fileName, CancellationToken ct = default)
    {
        return await context.Results.AnyAsync(r => r.FileName == fileName, ct);
    }
}
