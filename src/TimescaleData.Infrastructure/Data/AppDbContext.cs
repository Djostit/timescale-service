using Microsoft.EntityFrameworkCore;
using TimescaleData.Domain.Entities;

namespace TimescaleData.Infrastructure.Data;

/// <summary>
/// Контекст базы данных приложения для работы с EF Core
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    /// <summary>
    /// Таблица записей со значениями
    /// </summary>
    public DbSet<ValueRecord> Values => Set<ValueRecord>();

    /// <summary>
    /// Таблица агрегированных результатов
    /// </summary>
    public DbSet<Result> Results => Set<Result>();

    /// <summary>
    /// Настраивает конфигурации моделей при инициализации контекста
    /// </summary>
    /// <param name="modelBuilder">Построитель моделей</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
