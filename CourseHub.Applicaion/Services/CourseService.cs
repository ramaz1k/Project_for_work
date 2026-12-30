using CourseHub.Applicaion.DTOs.Courses;
using CourseHub.Applicaion.Interfaces;
using CourseHub.Domain.Entities;

namespace CourseHub.Applicaion.Services;

public class CourseService : ICourseService
{
    private readonly ICourseRepository _courseRepository;
    public CourseService (ICourseRepository courseRepository)
    {
        _courseRepository =courseRepository;
    }
    public async Task<CourseDto> CreateCourseAsync(CreateCourse dto)
    {
       var course=new Course(dto.Name,dto.Price,dto.Description);
       await _courseRepository.AddCourseAsync(course);
        return new CourseDto
        {
            Id=course.Id,
            Name=course.Name,
            Price=course.Price,
            Description=course.Description
        };
    }

    public async Task<bool> DeleteCourseAsync(Guid id)
    {
       return await _courseRepository.DeleteCourseAsync(id);
    }

    public async Task<List<CourseDto>> GetCoursesAsync()
    {
        var courses=await _courseRepository.GetCoursesAsync();
        var CourseDto=courses.Select(cours=>new CourseDto
        {
            Id=cours.Id,
            Name=cours.Name,
            Price=cours.Price,
            Description=cours.Description
        }).ToList();
        return CourseDto;
    }

    public Task<bool> UpdateNameAsync(Guid id, string newname)
    {
        return _courseRepository.UpdateNameAsync(id,newname);
    }

}
