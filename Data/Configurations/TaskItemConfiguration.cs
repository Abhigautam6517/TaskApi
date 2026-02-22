using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskApi.Entities;

namespace TaskApi.Data.Configurations;

public class TaskItemConfiguration : IEntityTypeConfiguration<TaskItem>
{
    public void Configure(EntityTypeBuilder<TaskItem> builder)
    {
        builder.ToTable("Tasks");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .ValueGeneratedOnAdd();

        builder.Property(e => e.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(e => e.Description)
            .HasMaxLength(int.MaxValue);

        builder.Property(e => e.DueDate)
            .HasColumnType("datetime2");

        builder.Property(e => e.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(e => e.Remarks)
            .HasMaxLength(int.MaxValue);

        builder.Property(e => e.CreatedOn)
            .HasColumnType("datetime2")
            .IsRequired();

        builder.Property(e => e.LastUpdatedOn)
            .HasColumnType("datetime2");

        builder.Property(e => e.CreatedBy)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.LastUpdatedBy)
            .HasMaxLength(100);

        builder.HasIndex(e => e.Title);
        builder.HasIndex(e => e.Status);
        builder.HasIndex(e => e.DueDate);
    }
}
