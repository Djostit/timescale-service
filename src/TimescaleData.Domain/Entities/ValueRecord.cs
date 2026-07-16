namespace TimescaleData.Domain.Entities;

/// <summary>
/// Представляет одну запись, полученную из CSV-файла
/// </summary>
public class ValueRecord
{
    public long Id { get; set; }

    /// <summary>
    /// Имя исходного CSV-файла
    /// </summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>
    /// Время начала операции (в UTC)
    /// </summary>
    public DateTime Date { get; set; }

    /// <summary>
    /// Время выполнения операции в секундах
    /// </summary>
    public double ExecutionTime { get; set; }

    /// <summary>
    /// Числовое значение метрики
    /// </summary>
    public double Value { get; set; }

    public long ResultId { get; set; }
    public Result Result { get; set; } = null!;
}
