namespace TimescaleData.Application.DTOs;

/// <summary>
/// Объект передачи данных (DTO), представляющий одну запись со значением
/// </summary>
public class ValueRecordDto
{
    public long Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public double ExecutionTime { get; set; }
    public double Value { get; set; }
}
