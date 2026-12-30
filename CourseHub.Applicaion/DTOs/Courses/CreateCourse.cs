namespace CourseHub.Applicaion.DTOs.Courses;

public class CreateCourse
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Description { get; set; } = string.Empty;
}
