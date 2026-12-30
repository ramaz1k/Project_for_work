using CourseHub.Applicaion.DTOs.Enrolments;
using CourseHub.Applicaion.Interfaces;
using CourseHub.Domain.Entities;


namespace CourseHub.Applicaion.Services;

public class EnrollmentService :IEnrollmentService
{
   private readonly IEnrollmentRepository _enrollRepository;

   public EnrollmentService (IEnrollmentRepository enrollmentRepository)
    {
        _enrollRepository=enrollmentRepository;
    } 


    public async Task<EnrollmentDto> CreateEnrollmentAsync(CreateEnrollmentDto dto)
    {
        var res= new Enrollment(dto.studentid,dto.courseid);
         await _enrollRepository.AddEnrollmentAsync(res);
         return new EnrollmentDto
         {
            Id=res.Id,
            StudentId=res.StudentId,
            CourseId=res.CourseId,
            EnrolledAt=res.EnrolledAt,
            Status=res.Status
         };
    }

    public async Task<List<EnrollmentDto>>ReadEnrollmentsAsync()
    {
     var res=await _enrollRepository.ReadAllEnrollmentAsync();
    var enroldto=res.Select(enroll=>new EnrollmentDto
    {
        Id=enroll.Id,
        StudentId=enroll.StudentId,
        CourseId=enroll.CourseId,
        EnrolledAt=enroll.EnrolledAt,
        Status=enroll.Status  
    }).ToList();
    return enroldto;
    }
    public async Task<bool>UpdateEnrollmentStatus (Guid id,UpdateEnrollmentStatus update)
    {
        var res=await _enrollRepository.UpdateStatusEnrollmentAsync(id,update.enrollmentStatus);
        return res;

    }
    public async Task<bool> DeleteEnrollmentAsync(Guid id)
    {
        var del=await _enrollRepository.DeleteEnrollmentAsync(id);
        return del;
    }




}
