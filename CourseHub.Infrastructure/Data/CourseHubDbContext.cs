using CourseHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CourseHub.Infrastructure.Data;



public class CourseHubDbContext :DbContext
{
    public CourseHubDbContext(DbContextOptions<CourseHubDbContext> options):base(options)
    {
        
    }

    public DbSet<Student> Students{get;set;}    
    public DbSet<Course> Courses{get;set;}
    public DbSet<Enrollment> Enrollments {get;set;}
    

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(CourseHubDbContext).Assembly
        );

        base.OnModelCreating(modelBuilder);
    }

}
