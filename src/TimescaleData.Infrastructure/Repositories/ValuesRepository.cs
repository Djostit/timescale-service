using Microsoft.EntityFrameworkCore;
using TimescaleData.Domain.Entities;
using TimescaleData.Infrastructure.Data;

namespace TimescaleData.Infrastructure.Repositories;

/// <summary>
/// Репозиторий для работы с записями значений в базе данных
/// </summary>
public class ValuesRepository(AppDbContext context) : IValuesRepository
{
    /// <summary>
    /// Удаляет все значения, связанные с указанным именем файла
    /// </summary>
    /// <param name="fileName">Имя файла</param>
    /// <param name="ct">Токен отмены операции</param>
    public async Task DeleteByFileName(string fileName, CancellationToken ct = default)
    {
        await context.Values
            .Where(v => v.FileName == fileName)
            .ExecuteDeleteAsync(ct);
    }

    /// <summary>
    /// Добавляет коллекцию записей значений в базу данных
    /// </summary>
    /// <param name="values">Коллекция записей значений</param>
    /// <param name="ct">Токен отмены операции</param>
    public async Task AddRange(IEnumerable<ValueRecord> values, CancellationToken ct = default)
    {
        await context.Values.AddRangeAsync(values, ct);
    }

    /// <summary>
    /// Возвращает последние N записей значений для файла, упорядоченные по дате по убыванию
    /// </summary>
    /// <param name="fileName">Имя файла CSV</param>
    /// <param name="count">Количество записей</param>
    /// <param name="ct">Токен отмены операции</param>
    /// <returns>Список записей значений</returns>
    public async Task<List<ValueRecord>> GetLastByFileName(string fileName, int count, CancellationToken ct = default)
    {
        return await context.Values
            .AsNoTracking()
            .Where(v => v.FileName == fileName)
            .OrderByDescending(v => v.Date)
            .Take(count)
            .ToListAsync(ct);
    }
}
