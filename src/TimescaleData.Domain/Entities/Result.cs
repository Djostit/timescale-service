namespace TimescaleData.Domain.Entities;

/// <summary>
/// Агрегированные результаты, рассчитанные по значениям из одного CSV-файла
/// </summary>
public class Result
{
    public long Id { get; set; }

    /// <summary>
    /// Имя исходного CSV-файла (уникальное)
    /// </summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>
    /// Разница во времени в секундах (максимальная дата минус минимальная дата)
    /// </summary>
    public double TimeDeltaSeconds { get; set; }

    /// <summary>
    /// Самая ранняя дата — время начала первой операции
    /// </summary>
    public DateTime MinDate { get; set; }

    /// <summary>
    /// Среднее время выполнения по всем записям
    /// </summary>
    public double AverageExecutionTime { get; set; }

    /// <summary>
    /// Среднее значение всех записей
    /// </summary>
    public double AverageValue { get; set; }

    /// <summary>
    /// Медиана всех значений
    /// </summary>
    public double MedianValue { get; set; }

    /// <summary>
    /// Максимальное значение
    /// </summary>
    public double MaxValue { get; set; }

    /// <summary>
    /// Минимальное значение
    /// </summary>
    public double MinValue { get; set; }

    public ICollection<ValueRecord> Values { get; set; } = new List<ValueRecord>();
}
