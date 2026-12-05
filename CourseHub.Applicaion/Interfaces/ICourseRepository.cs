using CourseHub.Domain.Entities;

namespace CourseHub.Applicaion.Interfaces;

public interface ICourseRepository
{
  Task AddCourseAsync(Course course);
  Task<List<Course>>GetCoursesAsync();
  Task<bool> UpdateNameAsync(Guid id,string newName);
  Task <bool>DeleteCourseAsync(Guid id);
}
