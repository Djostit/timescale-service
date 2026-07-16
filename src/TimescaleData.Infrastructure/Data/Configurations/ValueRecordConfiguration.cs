using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TimescaleData.Domain.Entities;

namespace TimescaleData.Infrastructure.Data.Configurations;

/// <summary>
/// Конфигурация сущности ValueRecord для Entity Framework Core
/// </summary>
public class ValueRecordConfiguration : IEntityTypeConfiguration<ValueRecord>
{
    /// <summary>
    /// Настраивает свойства и связи таблицы записей со значениями
    /// </summary>
    /// <param name="builder">Построитель типов сущностей</param>
    public void Configure(EntityTypeBuilder<ValueRecord> builder)
    {
        builder.ToTable("Values");

        builder.HasKey(v => v.Id);

        builder.Property(v => v.FileName)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(v => v.Date)
            .IsRequired();

        builder.Property(v => v.ExecutionTime)
            .IsRequired();

        builder.Property(v => v.Value)
            .IsRequired();

        builder.HasIndex(v => v.FileName);
        builder.HasIndex(v => v.Date);
    }
}
