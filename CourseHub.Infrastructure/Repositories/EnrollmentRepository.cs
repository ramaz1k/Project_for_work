using CourseHub.Applicaion.Interfaces;
using CourseHub.Domain.Entities;
using CourseHub.Domain.Enums;
using CourseHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CourseHub.Infrastructure.Repositories;

public class EnrollmentRepository : IEnrollmentRepository
{
    private readonly CourseHubDbContext _context;

    public EnrollmentRepository(CourseHubDbContext context)
    {
        _context=context;
    }


    public async Task AddEnrollmentAsync(Enrollment enrollment)
    {
     await _context.AddAsync(enrollment);
    await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteEnrollmentAsync(Guid id)
    {
    var enroll=await _context.Enrollments.FirstOrDefaultAsync(e=>e.Id==id);
        if (enroll == null)
        {
            return false;
        }        
         _context.Enrollments.Remove(enroll);
         await _context.SaveChangesAsync();
         return true;

    }

    public async Task<List<Enrollment>> ReadAllEnrollmentAsync()
    {
        return await _context.Enrollments.ToListAsync();

    }

    public async Task<bool> UpdateStatusEnrollmentAsync(Guid id, EnrollmentStatus status)
    {
        var enroll = await _context.Enrollments.FirstOrDefaultAsync(e => e.Id == id);
        if (enroll == null)
        {
            return false;
        }
        enroll.UpdateStatus(status);
        await _context.SaveChangesAsync();
        return true;

    }

}
