using EmployeeManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmployeeManagement.Infrastructure.Persistence.Configurations;

public sealed class UserActivityLogConfiguration : IEntityTypeConfiguration<UserActivityLog>
{
    public void Configure(EntityTypeBuilder<UserActivityLog> builder)
    {
        builder.ToTable("UserActivityLogs");

        builder.HasKey(log => log.Id);

        builder.Property(log => log.Username)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(log => log.Action)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(log => log.EntityType)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(log => log.EntityId)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(log => log.Details)
            .HasMaxLength(1000)
            .IsRequired();

        builder.Property(log => log.CreatedAtUtc).IsRequired();

        builder.HasIndex(log => log.CreatedAtUtc)
            .HasDatabaseName("IX_UserActivityLogs_CreatedAtUtc");

        builder.HasOne(log => log.User)
            .WithMany()
            .HasForeignKey(log => log.UserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
