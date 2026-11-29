using EmployeeManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmployeeManagement.Infrastructure.Persistence.Configurations;

public sealed class ModuleConfiguration : IEntityTypeConfiguration<Module>
{
    public void Configure(EntityTypeBuilder<Module> builder)
    {
        builder.ToTable("Modules");

        builder.HasKey(module => module.Id);

        builder.Property(module => module.Code)
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(module => module.Code)
            .IsUnique()
            .HasDatabaseName("UX_Modules_Code");

        builder.Property(module => module.Name)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(module => module.Description)
            .HasMaxLength(300)
            .IsRequired();
    }
}
