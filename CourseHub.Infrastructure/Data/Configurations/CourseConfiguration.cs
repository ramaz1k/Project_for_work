using CourseHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace CourseHub.Infrastructure.Data.Configurations;


public class CourseConfiguration:IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.HasKey(c=>c.Id);

        builder.Property(c=>c.Name)
        .IsRequired()
        .HasMaxLength(200);

        builder.Property(c=>c.Price)
        .IsRequired()
        .HasPrecision(10,2);


        builder.Property(c=>c.Description)
        .IsRequired()
        .HasMaxLength(1000);

        builder.Property(c=>c.CreatedAt)
        .IsRequired();

        builder.Property(c => c.IsActive)
       .IsRequired();

    }
}
