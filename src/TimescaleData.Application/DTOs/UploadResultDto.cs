namespace TimescaleData.Application.DTOs;

/// <summary>
/// Объект передачи данных (DTO), возвращаемый после успешной загрузки CSV-файла
/// </summary>
public class UploadResultDto
{
    public string FileName { get; set; } = string.Empty;
    public int RecordsCount { get; set; }
    public ResultDto Result { get; set; } = null!;
}
