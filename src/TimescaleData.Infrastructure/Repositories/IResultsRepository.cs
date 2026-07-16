using TimescaleData.Domain.Entities;

namespace TimescaleData.Infrastructure.Repositories;

/// <summary>
/// Интерфейс репозитория для работы с результатами
/// </summary>
public interface IResultsRepository
{
    /// <summary>
    /// Возвращает результат по имени файла или null, если ничего не найдено
    /// </summary>
    /// <param name="fileName">Имя файла CSV</param>
    /// <param name="ct">Токен отмены операции</param>
    /// <returns>Результат или null</returns>
    Task<Result?> GetByFileName(string fileName, CancellationToken ct = default);

    /// <summary>
    /// Добавляет новый результат в базу данных
    /// </summary>
    /// <param name="result">Сущность результата</param>
    /// <param name="ct">Токен отмены операции</param>
    Task Add(Result result, CancellationToken ct = default);

    /// <summary>
    /// Обновляет существующий результат
    /// </summary>
    /// <param name="result">Сущность результата с изменениями</param>
    void Update(Result result);

    /// <summary>
    /// Удаляет результат и связанные с ним записи
    /// </summary>
    /// <param name="result">Сущность удаляемого результата</param>
    void Remove(Result result);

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
    Task<List<Result>> Query(
        string? fileName = null,
        DateTime? minDate = null,
        DateTime? maxDate = null,
        double? minAverageValue = null,
        double? maxAverageValue = null,
        double? minAverageExecutionTime = null,
        double? maxAverageExecutionTime = null,
        CancellationToken ct = default);

    /// <summary>
    /// Проверяет, существуют ли записи для указанного имени файла
    /// </summary>
    /// <param name="fileName">Имя файла</param>
    /// <param name="ct">Токен отмены операции</param>
    /// <returns>True, если файл существует; иначе false</returns>
    Task<bool> ExistsByFileName(string fileName, CancellationToken ct = default);
}
