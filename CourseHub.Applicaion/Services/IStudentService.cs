using CourseHub.Applicaion.DTOs.Students;

namespace CourseHub.Applicaion.Services;

public interface IStudentService
{
    Task<StudentDto> CreateAsync(CreateStudentDto dto);
    Task<List<StudentDto>> GetAllAsync();
    Task<bool> DeleteAsync(Guid id);
    Task<bool> UpdateNameAsync(Guid id,UpdateNameDto dto);
   
}