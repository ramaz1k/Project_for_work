using CourseHub.Applicaion.Interfaces;
using CourseHub.Domain.Entities;
using CourseHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CourseHub.Infrastructure.Repositories;

public class CourseRepository : ICourseRepository
{
    private readonly CourseHubDbContext _context;
    public CourseRepository(CourseHubDbContext context)
    {
        _context=context;
    }
    public async Task AddCourseAsync(Course course)
    {
       await _context.Courses.AddAsync(course);
       await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteCourseAsync(Guid id)
    {
       var course=await _context.Courses.FirstOrDefaultAsync(c=>c.Id==id);
        if (course == null)
        {
            return false;
        }

        _context.Courses.Remove(course);
       await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<Course>> GetCoursesAsync()
    {
        return await _context.Courses.ToListAsync();

    }

    public async Task<bool> UpdateNameAsync(Guid id, string newName)
    {
        var course=await _context.Courses.FirstOrDefaultAsync(c=>c.Id==id);
        if (course == null)
        {
            return false;
        }
        course.UpdateCourseName(newName);
        await _context.SaveChangesAsync();
        return true;
    }


}





