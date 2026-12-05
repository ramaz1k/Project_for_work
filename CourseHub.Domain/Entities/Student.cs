namespace CourseHub.Domain.Entities;



public class Student
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Email { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public Student(string name, string email)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Некоректное Имя", nameof(name));
        }
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Некоректный Эмаил", nameof(email));
        }

        Id=Guid.NewGuid();
        Name=name;
        Email=email;
        CreatedAt=DateTime.UtcNow;

    }
    
    public void UpdateName (string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
        {
            throw new ArgumentException("Name cannot be empty");
        }
        Name=newName;
    }

    public ICollection<Enrollment> Enrollments {get;private set;}=new List<Enrollment>();
}


