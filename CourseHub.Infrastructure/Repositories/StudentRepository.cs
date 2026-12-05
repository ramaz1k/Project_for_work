using CourseHub.Applicaion.Interfaces;
using CourseHub.Domain.Entities;
using CourseHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CourseHub.Infrastructure.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly CourseHubDbContext _context;

    public StudentRepository(CourseHubDbContext context)
    {
        _context=context;
    }

    
    public async Task AddAsync(Student student)
    {
      _context.Students.Add(student);
        await _context.SaveChangesAsync();
    }
    

    public async Task<bool> DeleteAsync(Guid id)
    {
        var student=await _context.Students.FirstOrDefaultAsync(s=>s.Id==id);
        if (student == null)
        {
            return false;
        }
         _context.Students.Remove(student);
         await _context.SaveChangesAsync();
        return true;
    }


    public async Task<bool> EmailExistsAsync(string email)
    {
        return await _context.Students.AnyAsync(s => s.Email == email);
    }

    public async Task<List<Student>> GetAllAsync()
    {
       return  await _context.Students.ToListAsync();
    }

    public async Task<bool> UpdateNameAsync(Guid id, string newName)
    {
        var student= await _context.Students.FirstOrDefaultAsync(s=>s.Id==id);
        if (student == null)
        {
            return false;
        }
        student.UpdateName(newName);
        await _context.SaveChangesAsync();
        return true;
    }

}