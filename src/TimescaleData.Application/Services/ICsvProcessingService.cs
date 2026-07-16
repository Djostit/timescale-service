using Microsoft.AspNetCore.Http;
using TimescaleData.Application.DTOs;

namespace TimescaleData.Application.Services;

/// <summary>
/// Интерфейс службы обработки загруженных файлов CSV
/// </summary>
public interface ICsvProcessingService
{
    /// <summary>
    /// Обрабатывает загруженный файл CSV: проверяет данные, сохраняет значения и рассчитывает агрегированные результаты
    /// </summary>
    /// <param name="file">Загруженный файл CSV</param>
    /// <param name="ct">Токен отмены операции</param>
    /// <returns>Результат загрузки с рассчитанными агрегатами</returns>
    Task<UploadResultDto> ProcessFile(IFormFile file, CancellationToken ct = default);

    /// <summary>
    /// Удаляет все данные, связанные с указанным файлом
    /// </summary>
    /// <param name="fileName">Имя файла CSV</param>
    /// <param name="ct">Токен отмены операции</param>
    /// <returns>True, если данные были удалены; иначе false, если файл не найден</returns>
    Task<bool> DeleteFile(string fileName, CancellationToken ct = default);
}
