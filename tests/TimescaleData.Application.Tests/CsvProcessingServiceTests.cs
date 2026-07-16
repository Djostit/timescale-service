using FluentAssertions;
using TimescaleData.Application.Services;
using TimescaleData.Application.Validators;

namespace TimescaleData.Application.Tests;

/// <summary>
/// Тесты для CsvProcessingService.ComputeResult — проверяют логику расчета агрегатов
/// </summary>
public class CsvProcessingServiceTests
{
    /// <summary>
    /// Проверяет расчет разницы во времени между первой и последней записью
    /// </summary>
    [Fact]
    public void ComputeResult_ShouldCalculateTimeDelta()
    {
        var rows = new List<CsvValidator.CsvRow>
        {
            new(new DateTime(2024, 1, 1, 10, 0, 0, DateTimeKind.Utc), 1.0, 100.0),
            new(new DateTime(2024, 1, 1, 10, 0, 30, DateTimeKind.Utc), 2.0, 200.0),
            new(new DateTime(2024, 1, 1, 10, 1, 0, DateTimeKind.Utc), 3.0, 300.0),
        };

        var result = CsvProcessingService.ComputeResult("test.csv", rows);

        result.TimeDeltaSeconds.Should().Be(60.0); // 10:01:00 - 10:00:00
    }

    /// <summary>
    /// Проверяет определение самой ранней даты в файле
    /// </summary>
    [Fact]
    public void ComputeResult_ShouldCalculateMinDate()
    {
        var rows = new List<CsvValidator.CsvRow>
        {
            new(new DateTime(2024, 1, 1, 12, 0, 0, DateTimeKind.Utc), 1.0, 100.0),
            new(new DateTime(2024, 1, 1, 10, 0, 0, DateTimeKind.Utc), 2.0, 200.0),
            new(new DateTime(2024, 1, 1, 11, 0, 0, DateTimeKind.Utc), 3.0, 300.0),
        };

        var result = CsvProcessingService.ComputeResult("test.csv", rows);

        result.MinDate.Should().Be(new DateTime(2024, 1, 1, 10, 0, 0, DateTimeKind.Utc));
    }

    /// <summary>
    /// Проверяет расчет среднего времени выполнения
    /// </summary>
    [Fact]
    public void ComputeResult_ShouldCalculateAverageExecutionTime()
    {
        var rows = new List<CsvValidator.CsvRow>
        {
            new(new DateTime(2024, 1, 1, 10, 0, 0, DateTimeKind.Utc), 1.0, 100.0),
            new(new DateTime(2024, 1, 1, 11, 0, 0, DateTimeKind.Utc), 2.0, 200.0),
            new(new DateTime(2024, 1, 1, 12, 0, 0, DateTimeKind.Utc), 3.0, 300.0),
        };

        var result = CsvProcessingService.ComputeResult("test.csv", rows);

        result.AverageExecutionTime.Should().Be(2.0);
    }

    /// <summary>
    /// Проверяет расчет среднего значения метрики
    /// </summary>
    [Fact]
    public void ComputeResult_ShouldCalculateAverageValue()
    {
        var rows = new List<CsvValidator.CsvRow>
        {
            new(new DateTime(2024, 1, 1, 10, 0, 0, DateTimeKind.Utc), 1.0, 100.0),
            new(new DateTime(2024, 1, 1, 11, 0, 0, DateTimeKind.Utc), 2.0, 200.0),
            new(new DateTime(2024, 1, 1, 12, 0, 0, DateTimeKind.Utc), 3.0, 300.0),
        };

        var result = CsvProcessingService.ComputeResult("test.csv", rows);

        result.AverageValue.Should().Be(200.0);
    }

    /// <summary>
    /// Проверяет расчет медианы при нечетном количестве записей
    /// </summary>
    [Fact]
    public void ComputeResult_OddCount_ShouldCalculateMedianCorrectly()
    {
        var rows = new List<CsvValidator.CsvRow>
        {
            new(new DateTime(2024, 1, 1, 10, 0, 0, DateTimeKind.Utc), 1.0, 10.0),
            new(new DateTime(2024, 1, 1, 11, 0, 0, DateTimeKind.Utc), 1.0, 30.0),
            new(new DateTime(2024, 1, 1, 12, 0, 0, DateTimeKind.Utc), 1.0, 20.0),
        };

        var result = CsvProcessingService.ComputeResult("test.csv", rows);

        result.MedianValue.Should().Be(20.0);
    }

    /// <summary>
    /// Проверяет расчет медианы при четном количестве записей
    /// </summary>
    [Fact]
    public void ComputeResult_EvenCount_ShouldCalculateMedianCorrectly()
    {
        var rows = new List<CsvValidator.CsvRow>
        {
            new(new DateTime(2024, 1, 1, 10, 0, 0, DateTimeKind.Utc), 1.0, 10.0),
            new(new DateTime(2024, 1, 1, 11, 0, 0, DateTimeKind.Utc), 1.0, 30.0),
            new(new DateTime(2024, 1, 1, 12, 0, 0, DateTimeKind.Utc), 1.0, 20.0),
            new(new DateTime(2024, 1, 1, 13, 0, 0, DateTimeKind.Utc), 1.0, 40.0),
        };

        var result = CsvProcessingService.ComputeResult("test.csv", rows);

        result.MedianValue.Should().Be(25.0); // (20 + 30) / 2
    }

    /// <summary>
    /// Проверяет расчет минимального и максимального значений
    /// </summary>
    [Fact]
    public void ComputeResult_ShouldCalculateMinMaxValues()
    {
        var rows = new List<CsvValidator.CsvRow>
        {
            new(new DateTime(2024, 1, 1, 10, 0, 0, DateTimeKind.Utc), 1.0, 50.0),
            new(new DateTime(2024, 1, 1, 11, 0, 0, DateTimeKind.Utc), 1.0, 10.0),
            new(new DateTime(2024, 1, 1, 12, 0, 0, DateTimeKind.Utc), 1.0, 90.0),
        };

        var result = CsvProcessingService.ComputeResult("test.csv", rows);

        result.MinValue.Should().Be(10.0);
        result.MaxValue.Should().Be(90.0);
    }

    /// <summary>
    /// Проверяет расчет агрегатов, когда в файле всего одна строка
    /// </summary>
    [Fact]
    public void ComputeResult_SingleRow_ShouldHandleCorrectly()
    {
        var rows = new List<CsvValidator.CsvRow>
        {
            new(new DateTime(2024, 1, 1, 10, 0, 0, DateTimeKind.Utc), 5.0, 42.0),
        };

        var result = CsvProcessingService.ComputeResult("test.csv", rows);

        result.TimeDeltaSeconds.Should().Be(0.0);
        result.MinDate.Should().Be(new DateTime(2024, 1, 1, 10, 0, 0, DateTimeKind.Utc));
        result.AverageExecutionTime.Should().Be(5.0);
        result.AverageValue.Should().Be(42.0);
        result.MedianValue.Should().Be(42.0);
        result.MaxValue.Should().Be(42.0);
        result.MinValue.Should().Be(42.0);
    }

    /// <summary>
    /// Проверяет, что имя файла правильно устанавливается в результате
    /// </summary>
    [Fact]
    public void ComputeResult_ShouldSetFileName()
    {
        var rows = new List<CsvValidator.CsvRow>
        {
            new(new DateTime(2024, 1, 1, 10, 0, 0, DateTimeKind.Utc), 1.0, 100.0),
        };

        var result = CsvProcessingService.ComputeResult("my_report.csv", rows);

        result.FileName.Should().Be("my_report.csv");
    }
}
