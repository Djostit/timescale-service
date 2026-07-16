namespace TimescaleData.Application.Services;

/// <summary>
/// Исключение, которое выбрасывается при ошибке валидации CSV-файла
/// </summary>
/// <remarks>
/// Создает новый экземпляр исключения валидации с указанием списка ошибок
/// </remarks>
/// <param name="errors">Список сообщений об ошибках</param>
public class ValidationException(List<string> errors) : Exception("Ошибка валидации: " + string.Join("; ", errors))
{
    public List<string> Errors { get; } = errors;
}
