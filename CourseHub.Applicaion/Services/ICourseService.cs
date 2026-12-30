using CourseHub.Applicaion.DTOs.Courses;

namespace CourseHub.Applicaion.Services;

public interface ICourseService
{ 
    public Task<CourseDto> CreateCourseAsync(CreateCourse dto);
    public Task<bool> DeleteCourseAsync(Guid id);
    public Task<List<CourseDto>> GetCoursesAsync();
    public Task<bool> UpdateNameAsync(Guid id,string newname);

}
