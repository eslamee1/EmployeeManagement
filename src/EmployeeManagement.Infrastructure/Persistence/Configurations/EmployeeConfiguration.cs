using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmployeeManagement.Infrastructure.Persistence.Configurations;

public sealed class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.ToTable("Employees", table =>
        {
            table.HasCheckConstraint("CK_Employees_BaseMonthlySalary_Positive", "[BaseMonthlySalary] > 0");
            table.HasCheckConstraint("CK_Employees_Status_Valid", "[Status] IN ('Active', 'Inactive')");
        });

        builder.HasKey(employee => employee.Id);

        builder.Property(employee => employee.FullName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(employee => employee.Email)
            .HasMaxLength(254)
            .IsRequired();

        // Emails are stored normalised (trimmed, lower-case), so a plain unique index is enough
        // to enforce uniqueness even when two requests race each other.
        builder.HasIndex(employee => employee.Email)
            .IsUnique()
            .HasDatabaseName("UX_Employees_Email");

        builder.Property(employee => employee.JobTitle)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(employee => employee.Department)
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(employee => employee.Department)
            .HasDatabaseName("IX_Employees_Department");

        builder.Property(employee => employee.HireDate)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(employee => employee.BaseMonthlySalary)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(employee => employee.Status)
            .HasConversion(
                status => status.ToString(),
                value => Enum.Parse<EmployeeStatus>(value))
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(employee => employee.CreatedAtUtc).IsRequired();
        builder.Property(employee => employee.UpdatedAtUtc).IsRequired();
    }
}
