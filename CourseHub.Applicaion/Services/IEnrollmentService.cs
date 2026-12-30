using CourseHub.Applicaion.DTOs.Enrolments;
namespace CourseHub.Applicaion.Services;

public interface IEnrollmentService
{
    public Task<EnrollmentDto> CreateEnrollmentAsync(CreateEnrollmentDto createEnrollmentDto);
    public Task<List<EnrollmentDto>>ReadEnrollmentsAsync();
    public Task<bool>UpdateEnrollmentStatus (Guid id,UpdateEnrollmentStatus update);
    public Task<bool> DeleteEnrollmentAsync(Guid id);
}
 