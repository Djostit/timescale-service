using Microsoft.AspNetCore.Http;
using TimescaleData.Application.DTOs;
using TimescaleData.Application.Validators;
using TimescaleData.Domain.Entities;
using TimescaleData.Infrastructure.Data;
using TimescaleData.Infrastructure.Repositories;

namespace TimescaleData.Application.Services;

/// <summary>
/// Служба обработки файлов CSV
/// </summary>
public class CsvProcessingService(
    AppDbContext dbContext,
    IValuesRepository valuesRepository,
    IResultsRepository resultsRepository) : ICsvProcessingService
{
    /// <summary>
    /// Обрабатывает загруженный файл CSV: проверяет данные, сохраняет значения и рассчитывает агрегированные результаты
    /// </summary>
    /// <param name="file">Загруженный файл CSV</param>
    /// <param name="ct">Токен отмены операции</param>
    /// <returns>Результат загрузки с рассчитанными агрегатами</returns>
    public async Task<UploadResultDto> ProcessFile(IFormFile file, CancellationToken ct = default)
    {
        if (file is null || file.Length == 0)
            throw new ArgumentException("Файл пуст или не предоставлен.");

        var fileName = file.FileName;

        string csvContent;
        using (var reader = new StreamReader(file.OpenReadStream()))
        {
            csvContent = await reader.ReadToEndAsync(ct);
        }

        var validationResult = CsvValidator.ValidateAndParse(csvContent);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var parsedRows = validationResult.Rows;

        var resultEntity = ComputeResult(fileName, parsedRows);

        // Транзакция для обеспечения атомарности операции
        await using var transaction = await dbContext.Database.BeginTransactionAsync(ct);

        try
        {
            // Полная перезапись: удаляем старые значения перед добавлением новых
            var existingResult = await resultsRepository.GetByFileName(fileName, ct);
            if (existingResult != null)
            {
                await valuesRepository.DeleteByFileName(fileName, ct);
                resultsRepository.Remove(existingResult);
                await dbContext.SaveChangesAsync(ct);
            }

            await resultsRepository.Add(resultEntity, ct);
            await dbContext.SaveChangesAsync(ct);

            var valueRecords = parsedRows.Select(row => new ValueRecord
            {
                FileName = fileName,
                Date = row.Date,
                ExecutionTime = row.ExecutionTime,
                Value = row.Value,
                ResultId = resultEntity.Id
            }).ToList();

            await valuesRepository.AddRange(valueRecords, ct);
            await dbContext.SaveChangesAsync(ct);

            await transaction.CommitAsync(ct);

            return new UploadResultDto
            {
                FileName = fileName,
                RecordsCount = valueRecords.Count,
                Result = MapToDto(resultEntity)
            };
        }
        catch
        {
            await transaction.RollbackAsync(ct);
            throw;
        }
    }

    /// <summary>
    /// Рассчитывает агрегированные метрики по строкам из CSV файла
    /// </summary>
    /// <param name="fileName">Имя файла CSV</param>
    /// <param name="rows">Список распарсенных строк</param>
    /// <returns>Сущность с расчитанными результатами</returns>
    internal static Result ComputeResult(string fileName, List<CsvValidator.CsvRow> rows)
    {
        var dates = rows.Select(r => r.Date).ToList();
        var executionTimes = rows.Select(r => r.ExecutionTime).ToList();
        var values = rows.Select(r => r.Value).ToList();

        var minDate = dates.Min();
        var maxDate = dates.Max();
        var timeDelta = (maxDate - minDate).TotalSeconds;

        var sortedValues = values.OrderBy(v => v).ToList();
        double median;
        int count = sortedValues.Count;
        if (count % 2 == 0)
        {
            median = (sortedValues[count / 2 - 1] + sortedValues[count / 2]) / 2.0;
        }
        else
        {
            median = sortedValues[count / 2];
        }

        return new Result
        {
            FileName = fileName,
            TimeDeltaSeconds = timeDelta,
            MinDate = minDate,
            AverageExecutionTime = executionTimes.Average(),
            AverageValue = values.Average(),
            MedianValue = median,
            MaxValue = values.Max(),
            MinValue = values.Min()
        };
    }

    /// <summary>
    /// Удаляет все данные, связанные с указанным файлом
    /// </summary>
    /// <param name="fileName">Имя файла CSV</param>
    /// <param name="ct">Токен отмены операции</param>
    /// <returns>True, если данные были удалены; иначе false, если файл не найден</returns>
    public async Task<bool> DeleteFile(string fileName, CancellationToken ct = default)
    {
        var existingResult = await resultsRepository.GetByFileName(fileName, ct);
        if (existingResult == null)
            return false;

        await using var transaction = await dbContext.Database.BeginTransactionAsync(ct);
        try
        {
            await valuesRepository.DeleteByFileName(fileName, ct);
            resultsRepository.Remove(existingResult);
            await dbContext.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            return true;
        }
        catch
        {
            await transaction.RollbackAsync(ct);
            throw;
        }
    }

    /// <summary>
    /// Преобразует сущность результата в объект передачи данных (DTO)
    /// </summary>
    /// <param name="result">Сущность результата</param>
    /// <returns>Заполненный DTO</returns>
    private static ResultDto MapToDto(Result result)
    {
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
