using TimescaleData.Domain.Entities;

namespace TimescaleData.Infrastructure.Repositories;

/// <summary>
/// Интерфейс репозитория для работы с записями значений
/// </summary>
public interface IValuesRepository
{
    /// <summary>
    /// Удаляет все значения, связанные с указанным именем файла
    /// </summary>
    /// <param name="fileName">Имя файла</param>
    /// <param name="ct">Токен отмены операции</param>
    Task DeleteByFileName(string fileName, CancellationToken ct = default);

    /// <summary>
    /// Добавляет коллекцию записей значений в базу данных
    /// </summary>
    /// <param name="values">Коллекция записей значений</param>
    /// <param name="ct">Токен отмены операции</param>
    Task AddRange(IEnumerable<ValueRecord> values, CancellationToken ct = default);

    /// <summary>
    /// Возвращает последние N записей значений для файла, упорядоченные по дате по убыванию
    /// </summary>
    /// <param name="fileName">Имя файла CSV</param>
    /// <param name="count">Количество записей</param>
    /// <param name="ct">Токен отмены операции</param>
    /// <returns>Список записей значений</returns>
    Task<List<ValueRecord>> GetLastByFileName(string fileName, int count, CancellationToken ct = default);
}
