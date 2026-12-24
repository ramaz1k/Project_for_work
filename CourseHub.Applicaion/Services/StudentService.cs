namespace CourseHub.Applicaion.Services;

using CourseHub.Applicaion.DTOs.Students;
using CourseHub.Applicaion.Interfaces;
using CourseHub.Domain.Entities;
using System.Linq;
public class StudentService : IStudentService
{
    private readonly IStudentRepository _studentRepository;

    public StudentService(IStudentRepository studentRepository)
    {
        _studentRepository = studentRepository;
    }

    public async Task<StudentDto> CreateAsync(CreateStudentDto dto)
    {
        var student = new Student(dto.Name, dto.Email);
        await _studentRepository.AddAsync(student);

        return new StudentDto
        {
            Id = student.Id,
            Name = student.Name,
            Email = student.Email,
            CreatedAt = student.CreatedAt

        };

    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        return await _studentRepository.DeleteAsync(id);
    }


    public async Task<List<StudentDto>> GetAllAsync()
    {
        var students = await _studentRepository.GetAllAsync();
        var StudentDto = students.Select(student => new StudentDto
        {
            Id = student.Id,
            Name = student.Name,
            Email = student.Email,
            CreatedAt = student.CreatedAt

        }
        ).ToList();

    return StudentDto;

    }

 

}
