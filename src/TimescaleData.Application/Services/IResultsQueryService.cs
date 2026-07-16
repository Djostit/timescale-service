using TimescaleData.Application.DTOs;

namespace TimescaleData.Application.Services;

/// <summary>
/// Интерфейс службы для запроса результатов и значений
/// </summary>
public interface IResultsQueryService
{
    /// <summary>
    /// Получает результаты, подходящие под указанные фильтры
    /// </summary>
    /// <param name="filter">Параметры фильтрации</param>
    /// <param name="ct">Токен отмены операции</param>
    /// <returns>Список результатов</returns>
    Task<List<ResultDto>> GetResults(ResultFilterDto filter, CancellationToken ct = default);

    /// <summary>
    /// Получает последние N записей со значениями для конкретного файла
    /// </summary>
    /// <param name="fileName">Имя файла</param>
    /// <param name="count">Количество записей</param>
    /// <param name="ct">Токен отмены операции</param>
    /// <returns>Список записей со значениями</returns>
    Task<List<ValueRecordDto>> GetLastValues(string fileName, int count = 10, CancellationToken ct = default);

    /// <summary>
    /// Получает единичный агрегированный результат для файла по его имени
    /// </summary>
    /// <param name="fileName">Имя файла CSV</param>
    /// <param name="ct">Токен отмены операции</param>
    /// <returns>Объект передачи данных результата или null, если не найден</returns>
    Task<ResultDto?> GetResultByFileName(string fileName, CancellationToken ct = default);
}
