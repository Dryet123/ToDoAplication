using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ToDoApplication.Entities;

namespace ToDoApplication.DataAccess.Configurations;

public class TodoTaskConfiguration : IEntityTypeConfiguration<TodoTask>
{
    public void Configure(EntityTypeBuilder<TodoTask> builder)
    {
        builder.ToTable("Tasks");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(t => t.Description)
            .HasMaxLength(2000);

        builder.Property(t => t.IsCompleted)
            .HasDefaultValue(false);

        builder.Property(t => t.Priority)
            .HasConversion<int>();

        builder.Property(t => t.CreatedAt)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.Property(t => t.DueDate)
            .HasColumnType("datetime2");

        builder.Property(t => t.CompletedAt)
            .HasColumnType("datetime2");

        builder.HasIndex(t => new { t.UserId, t.IsCompleted });

        builder.HasIndex(t => t.DueDate);
    }
}
