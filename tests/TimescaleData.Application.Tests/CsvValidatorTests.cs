using FluentAssertions;
using TimescaleData.Application.Validators;

namespace TimescaleData.Application.Tests;

/// <summary>
/// Тесты для CsvValidator — проверяют парсинг CSV и соблюдение бизнес-правил
/// </summary>
public class CsvValidatorTests
{
    /// <summary>
    /// Проверяет успешный парсинг корректного файла CSV
    /// </summary>
    [Fact]
    public void ValidCsv_ShouldParseSuccessfully()
    {
        var csv = """
            Date;ExecutionTime;Value
            2024-01-15T10:30:00.0000Z;1.5;100.25
            2024-01-15T11:00:00.0000Z;2.3;200.50
            2024-01-15T12:00:00.0000Z;0.8;50.75
            """;

        var result = CsvValidator.ValidateAndParse(csv);

        result.IsValid.Should().BeTrue();
        result.Rows.Should().HaveCount(3);
        result.Errors.Should().BeEmpty();
    }

    /// <summary>
    /// Проверяет успешный парсинг корректного файла CSV без строки заголовка
    /// </summary>
    [Fact]
    public void ValidCsv_WithoutHeader_ShouldParseSuccessfully()
    {
        var csv = """
            2024-01-15T10:30:00.0000Z;1.5;100.25
            2024-06-20T14:00:00.0000Z;2.0;50.0
            """;

        var result = CsvValidator.ValidateAndParse(csv);

        result.IsValid.Should().BeTrue();
        result.Rows.Should().HaveCount(2);
    }

    /// <summary>
    /// Проверяет ошибку валидации при загрузке пустого содержимого CSV
    /// </summary>
    [Fact]
    public void EmptyCsv_ShouldReturnError()
    {
        var result = CsvValidator.ValidateAndParse("");

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.Contains("пуст"));
    }

    /// <summary>
    /// Проверяет ошибку валидации, если файл содержит только строку заголовка
    /// </summary>
    [Fact]
    public void OnlyHeader_ShouldReturnError()
    {
        var csv = "Date;ExecutionTime;Value";

        var result = CsvValidator.ValidateAndParse(csv);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.Contains("как минимум 1"));
    }

    /// <summary>
    /// Проверяет ошибку валидации, если дата в строке ранее 2000 года
    /// </summary>
    [Fact]
    public void DateBeforeYear2000_ShouldReturnError()
    {
        var csv = """
            Date;ExecutionTime;Value
            1999-12-31T23:59:59.0000Z;1.0;10.0
            """;

        var result = CsvValidator.ValidateAndParse(csv);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.Contains("ранее минимально"));
    }

    /// <summary>
    /// Проверяет ошибку валидации, если дата в строке находится в будущем
    /// </summary>
    [Fact]
    public void FutureDate_ShouldReturnError()
    {
        var futureDate = DateTime.UtcNow.AddDays(1).ToString("yyyy-MM-ddTHH:mm:ss.ffffZ");
        var csv = $"Date;ExecutionTime;Value\n{futureDate};1.0;10.0";

        var result = CsvValidator.ValidateAndParse(csv);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.Contains("будущее"));
    }

    /// <summary>
    /// Проверяет ошибку валидации при отрицательном времени выполнения
    /// </summary>
    [Fact]
    public void NegativeExecutionTime_ShouldReturnError()
    {
        var csv = """
            Date;ExecutionTime;Value
            2024-01-15T10:30:00.0000Z;-1.0;10.0
            """;

        var result = CsvValidator.ValidateAndParse(csv);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.Contains("отрицательным"));
    }

    /// <summary>
    /// Проверяет ошибку валидации при отрицательном значении метрики
    /// </summary>
    [Fact]
    public void NegativeValue_ShouldReturnError()
    {
        var csv = """
            Date;ExecutionTime;Value
            2024-01-15T10:30:00.0000Z;1.0;-10.0
            """;

        var result = CsvValidator.ValidateAndParse(csv);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.Contains("отрицательным"));
    }

    /// <summary>
    /// Проверяет успешную валидацию при нулевом времени выполнения и значении
    /// </summary>
    [Fact]
    public void ZeroExecutionTimeAndValue_ShouldBeValid()
    {
        var csv = """
            Date;ExecutionTime;Value
            2024-01-15T10:30:00.0000Z;0;0
            """;

        var result = CsvValidator.ValidateAndParse(csv);

        result.IsValid.Should().BeTrue();
        result.Rows[0].ExecutionTime.Should().Be(0);
        result.Rows[0].Value.Should().Be(0);
    }

    /// <summary>
    /// Проверяет ошибку валидации при некорректном формате даты
    /// </summary>
    [Fact]
    public void InvalidDateFormat_ShouldReturnError()
    {
        var csv = """
            Date;ExecutionTime;Value
            not-a-date;1.0;10.0
            """;

        var result = CsvValidator.ValidateAndParse(csv);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.Contains("Неверный формат даты"));
    }

    /// <summary>
    /// Проверяет ошибку валидации при некорректном формате времени выполнения
    /// </summary>
    [Fact]
    public void InvalidExecutionTimeFormat_ShouldReturnError()
    {
        var csv = """
            Date;ExecutionTime;Value
            2024-01-15T10:30:00.0000Z;abc;10.0
            """;

        var result = CsvValidator.ValidateAndParse(csv);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.Contains("Неверное время выполнения"));
    }

    /// <summary>
    /// Проверяет ошибку валидации, если в строке отсутствует колонка (меньше 3 колонок)
    /// </summary>
    [Fact]
    public void MissingColumn_ShouldReturnError()
    {
        var csv = """
            Date;ExecutionTime;Value
            2024-01-15T10:30:00.0000Z;1.0
            """;

        var result = CsvValidator.ValidateAndParse(csv);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.Contains("Ожидалось 3 колонки"));
    }

    /// <summary>
    /// Проверяет сбор и возврат всех ошибок валидации, если в строке их несколько
    /// </summary>
    [Fact]
    public void MultipleErrors_ShouldReturnAllErrors()
    {
        var csv = """
            Date;ExecutionTime;Value
            1999-01-01T00:00:00.0000Z;-1.0;-5.0
            """;

        var result = CsvValidator.ValidateAndParse(csv);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().HaveCountGreaterOrEqualTo(3);
    }

    /// <summary>
    /// Проверяет валидность даты, находящейся ровно на граничной отметке 1 января 2000 года
    /// </summary>
    [Fact]
    public void ExactlyBoundaryDate_Jan2000_ShouldBeValid()
    {
        var csv = """
            Date;ExecutionTime;Value
            2000-01-01T00:00:00.0000Z;1.0;10.0
            """;

        var result = CsvValidator.ValidateAndParse(csv);

        result.IsValid.Should().BeTrue();
    }

    /// <summary>
    /// Проверяет успешную валидацию файла, содержащего ровно одну строку данных
    /// </summary>
    [Fact]
    public void SingleRow_ShouldBeValid()
    {
        var csv = """
            Date;ExecutionTime;Value
            2024-06-01T12:00:00.0000Z;3.5;99.9
            """;

        var result = CsvValidator.ValidateAndParse(csv);

        result.IsValid.Should().BeTrue();
        result.Rows.Should().HaveCount(1);
    }
}
