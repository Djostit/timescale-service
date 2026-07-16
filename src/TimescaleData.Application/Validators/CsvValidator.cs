using System.Globalization;

namespace TimescaleData.Application.Validators;

/// <summary>
/// Проверяет содержимое CSV-файла на соответствие бизнес-правилам
/// </summary>
public static class CsvValidator
{
    private static readonly DateTime MinAllowedDate = new(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    /// <summary>
    /// Представляет одну распарсенную строку CSV
    /// </summary>
    public record CsvRow(DateTime Date, double ExecutionTime, double Value);

    /// <summary>
    /// Результат валидации CSV — успех с распарсенными строками или неудача со списком ошибок
    /// </summary>
    public record ValidationResult(bool IsValid, List<CsvRow> Rows, List<string> Errors);

    /// <summary>
    /// Выполняет парсинг и валидацию содержимого CSV
    /// </summary>
    /// <param name="csvContent">Исходный текст CSV (с заголовком или без)</param>
    /// <returns>Результат валидации с записями или списком ошибок</returns>
    public static ValidationResult ValidateAndParse(string csvContent)
    {
        var errors = new List<string>();
        var rows = new List<CsvRow>();

        if (string.IsNullOrWhiteSpace(csvContent))
        {
            errors.Add("Файл CSV пуст");
            return new ValidationResult(false, rows, errors);
        }

        var lines = csvContent
            .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
            .ToList();

        if (lines.Count > 0 && IsHeader(lines[0]))
        {
            lines.RemoveAt(0);
        }

        if (lines.Count < 1)
        {
            errors.Add("Файл CSV должен содержать как минимум 1 строку с данными");
            return new ValidationResult(false, rows, errors);
        }

        // Защита от перегрузки памяти: ограничение до 10 000 строк
        if (lines.Count > 10_000)
        {
            errors.Add($"Файл CSV содержит {lines.Count} строк, но разрешено не более 10 000 строк");
            return new ValidationResult(false, rows, errors);
        }

        var now = DateTime.UtcNow;

        for (int i = 0; i < lines.Count; i++)
        {
            var lineNumber = i + 1;
            var line = lines[i].Trim();

            if (string.IsNullOrWhiteSpace(line))
                continue;

            var parts = line.Split(';');
            if (parts is not [var datePart, var timePart, var valuePart])
            {
                errors.Add($"Строка {lineNumber}: Ожидалось 3 колонки, разделенные ';', но найдено {parts.Length}");
                continue;
            }

            if (!DateTime.TryParse(datePart.Trim(), CultureInfo.InvariantCulture,
                    DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var date))
            {
                errors.Add($"Строка {lineNumber}: Неверный формат даты '{datePart.Trim()}'. Ожидался формат ISO 8601 (например, 2024-01-15T10:30:00.0000Z)");
                continue;
            }

            if (!double.TryParse(timePart.Trim(), CultureInfo.InvariantCulture, out var executionTime))
            {
                errors.Add($"Строка {lineNumber}: Неверное время выполнения '{timePart.Trim()}'. Ожидалось числовое значение");
                continue;
            }

            if (!double.TryParse(valuePart.Trim(), CultureInfo.InvariantCulture, out var value))
            {
                errors.Add($"Строка {lineNumber}: Неверное значение '{valuePart.Trim()}'. Ожидалось числовое значение");
                continue;
            }

            if (date < MinAllowedDate)
            {
                errors.Add($"Строка {lineNumber}: Дата '{date:O}' ранее минимально разрешенной даты (2000-01-01)");
            }

            // Проверка дат из будущего (возможны ложные ошибки при рассинхронизации часов)
            if (date > now)
            {
                errors.Add($"Строка {lineNumber}: Дата '{date:O}' указывает на будущее время");
            }

            if (executionTime < 0)
            {
                errors.Add($"Строка {lineNumber}: Время выполнения ({executionTime}) не может быть отрицательным");
            }

            if (value < 0)
            {
                errors.Add($"Строка {lineNumber}: Значение ({value}) не может быть отрицательным");
            }

            rows.Add(new CsvRow(date, executionTime, value));
        }

        return new ValidationResult(errors.Count == 0, rows, errors);
    }

    /// <summary>
    /// Проверяет, является ли строка заголовком CSV
    /// </summary>
    /// <param name="line">Строка для проверки</param>
    /// <returns>True, если строка похожа на заголовок; иначе false</returns>
    private static bool IsHeader(string line)
    {
        var lower = line.Trim().ToLowerInvariant();
        return lower.StartsWith("date") || lower.Contains("executiontime") || lower.Contains("value");
    }
}
