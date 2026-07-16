namespace TimescaleData.Application.DTOs;

/// <summary>
/// Параметры фильтрации при запросе результатов
/// </summary>
public class ResultFilterDto
{
    /// <summary>
    /// Фильтр по точному имени файла
    /// </summary>
    public string? FileName { get; set; }

    /// <summary>
    /// Минимальное время первой операции (включая указанное)
    /// </summary>
    public DateTime? MinDate { get; set; }

    /// <summary>
    /// Максимальное время первой операции (включая указанное)
    /// </summary>
    public DateTime? MaxDate { get; set; }

    /// <summary>
    /// Минимальное среднее значение показателей (включая указанное)
    /// </summary>
    public double? MinAverageValue { get; set; }

    /// <summary>
    /// Максимальное среднее значение показателей (включая указанное)
    /// </summary>
    public double? MaxAverageValue { get; set; }

    /// <summary>
    /// Минимальное среднее время выполнения (включая указанное)
    /// </summary>
    public double? MinAverageExecutionTime { get; set; }

    /// <summary>
    /// Максимальное среднее время выполнения (включая указанное)
    /// </summary>
    public double? MaxAverageExecutionTime { get; set; }
}
