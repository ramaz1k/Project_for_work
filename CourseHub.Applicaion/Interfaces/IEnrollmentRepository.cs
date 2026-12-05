using CourseHub.Domain.Entities;
using CourseHub.Domain.Enums;

namespace CourseHub.Applicaion.Interfaces;

public interface IEnrollmentRepository
{
    Task AddEnrollmentAsync(Enrollment enrollment);
    Task<List<Enrollment>>ReadAllEnrollmentAsync();
    Task<bool>UpdateStatusEnrollmentAsync(Guid id ,EnrollmentStatus status);
    Task<bool>DeleteEnrollmentAsync(Guid id);
}
