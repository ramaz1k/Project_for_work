using CourseHub.Domain.Enums;

namespace CourseHub.Applicaion.DTOs.Enrolments;

public class UpdateEnrollmentStatus
{
    public Guid id{get;set;}
    public EnrollmentStatus enrollmentStatus{get;set;}
}
