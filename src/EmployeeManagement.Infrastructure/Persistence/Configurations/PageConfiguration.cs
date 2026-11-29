using EmployeeManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmployeeManagement.Infrastructure.Persistence.Configurations;

public sealed class PageConfiguration : IEntityTypeConfiguration<Page>
{
    public void Configure(EntityTypeBuilder<Page> builder)
    {
        builder.ToTable("Pages");

        builder.HasKey(page => page.Id);

        builder.Property(page => page.Code)
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(page => page.Code)
            .IsUnique()
            .HasDatabaseName("UX_Pages_Code");

        builder.Property(page => page.Name)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(page => page.Route)
            .HasMaxLength(200)
            .IsRequired();

        builder.HasOne(page => page.Module)
            .WithMany(module => module.Pages)
            .HasForeignKey(page => page.ModuleId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
