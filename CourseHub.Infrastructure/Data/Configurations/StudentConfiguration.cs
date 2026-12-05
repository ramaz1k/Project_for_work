using CourseHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CourseHub.Infrastructure.Data.Configurations;

public class StudentConfiguration:IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.HasKey(c=>c.Id);

        builder.Property(c=>c.Name)
        .IsRequired()
        .HasMaxLength(100);


        builder.Property(c=>c.Email)
        .IsRequired()
        .HasMaxLength(254);

        builder.HasIndex(c=>c.Email)
        .IsUnique();

        builder.Property(c=>c.CreatedAt)
        .IsRequired();


    }
}
