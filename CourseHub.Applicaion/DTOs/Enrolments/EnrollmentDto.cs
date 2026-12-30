using CourseHub.Domain.Enums;

namespace CourseHub.Applicaion.DTOs.Enrolments;

public class EnrollmentDto
{  
    public Guid Id {get;set;}
    public Guid StudentId { get;  set; }
    public Guid CourseId { get;  set; }
    public DateTime EnrolledAt { get;  set; }
    public EnrollmentStatus Status { get;  set; }
}
