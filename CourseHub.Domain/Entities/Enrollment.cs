using System.Data;
using CourseHub.Domain.Enums;

namespace CourseHub.Domain.Entities;

public class Enrollment
{
    public Guid Id{get; private set;}
    public Guid StudentId {get; private set;}
    public Guid CourseId {get; private set;}
    public DateTime EnrolledAt {get; private set;}
    public EnrollmentStatus Status{get;private set;}   


    public Enrollment (Guid studentId,Guid courseId)
    {
        if (studentId == Guid.Empty)
        {
            throw new ArgumentException("Student ID cannot be empty");
        }
        if (courseId == Guid.Empty)
        {
            throw new ArgumentException("Course ID cannot be empty");
        }
        Id=Guid.NewGuid();
        StudentId=studentId;
        CourseId=courseId;
        EnrolledAt=DateTime.UtcNow;
        Status=EnrollmentStatus.Pending;
    }
    public void UpdateStatus(EnrollmentStatus status)
    {
        if (!Enum.IsDefined(status))
    throw new ArgumentException("Invalid enrollment status");
        Status=status;
    }

        public Student Student{get;private set;}=null!;
        public Course Course { get; private set; } = null!;
    }
