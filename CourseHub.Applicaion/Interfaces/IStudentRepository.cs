using CourseHub.Domain.Entities;

namespace CourseHub.Applicaion.Interfaces;

public interface IStudentRepository
{

    Task<List<Student>>GetAllAsync();
    Task<bool> UpdateNameAsync(Guid id,string NewName);

    Task AddAsync(Student student);
    Task<bool> EmailExistsAsync(string email);
    Task<bool>DeleteAsync(Guid id);
}
