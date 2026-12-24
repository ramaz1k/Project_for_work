namespace CourseHub.Domain.Entities;

public class Course
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public Decimal Price { get; private set; }
    public string Description { get; private set; }
    public DateTime CreatedAt {get;private set;}
    public bool IsActive{get;private set;}

    public Course(string name,decimal price,string description)
    {
        if(string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(nameof(name));
        }
        if(price<=0)
        {
            throw new ArgumentException(nameof(price));
        }

        Id=Guid.NewGuid();
        CreatedAt=DateTime.UtcNow;
        Name=name;
        Price=price;
        Description=description;
        IsActive=true;
    }
    public void UpdateCourseName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name cannot be empty");
        }
        Name=name;
    }
        public ICollection<Enrollment> Enrollments {get;private set;}=new List<Enrollment>();

}
