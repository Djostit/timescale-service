using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TimescaleData.Domain.Entities;

namespace TimescaleData.Infrastructure.Data.Configurations;

/// <summary>
/// Конфигурация сущности Result для Entity Framework Core
/// </summary>
public class ResultConfiguration : IEntityTypeConfiguration<Result>
{
    /// <summary>
    /// Настраивает свойства и связи таблицы результатов
    /// </summary>
    /// <param name="builder">Построитель типов сущностей</param>
    public void Configure(EntityTypeBuilder<Result> builder)
    {
        builder.ToTable("Results");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.FileName)
            .IsRequired()
            .HasMaxLength(256);

        builder.HasIndex(r => r.FileName)
            .IsUnique();

        builder.Property(r => r.MinDate)
            .IsRequired();

        builder.HasMany(r => r.Values)
            .WithOne(v => v.Result)
            .HasForeignKey(v => v.ResultId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
