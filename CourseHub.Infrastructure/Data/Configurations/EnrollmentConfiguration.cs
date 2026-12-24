using CourseHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CourseHub.Infrastructure.Data.Configurations;

public class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
{
    public void Configure(EntityTypeBuilder<Enrollment> builder)
    {
        builder.HasOne(e=>e.Student)
        .WithMany(s=>s.Enrollments)
        .HasForeignKey(e=>e.StudentId);



        builder.HasOne(e=>e.Course)
        .WithMany(c=>c.Enrollments)
        .HasForeignKey(e=>e.CourseId);



        builder.HasKey(e=>e.Id);

        
        builder.Property(e=>e.Status)
        .IsRequired();


        builder.Property(e=>e.EnrolledAt)
        .IsRequired();



    }
    
}
