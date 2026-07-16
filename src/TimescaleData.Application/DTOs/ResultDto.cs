namespace TimescaleData.Application.DTOs;

/// <summary>
/// Объект передачи данных (DTO) с агрегированными результатами файла
/// </summary>
public class ResultDto
{
    public long Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public double TimeDeltaSeconds { get; set; }
    public DateTime MinDate { get; set; }
    public double AverageExecutionTime { get; set; }
    public double AverageValue { get; set; }
    public double MedianValue { get; set; }
    public double MaxValue { get; set; }
    public double MinValue { get; set; }
}
