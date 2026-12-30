using Microsoft.AspNetCore.Mvc;
using CourseHub.Applicaion.Services;
using CourseHub.Applicaion.DTOs.Enrolments;

namespace CourseHub.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EnrollmentController : ControllerBase
{
    private readonly IEnrollmentService _enrollmentService;

    public EnrollmentController(IEnrollmentService enrollmentService)
    {
        _enrollmentService = enrollmentService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateEnrollmentAsync(CreateEnrollmentDto dto)
    {
        var enrollment = await _enrollmentService.CreateEnrollmentAsync(dto);
        return Ok(enrollment);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllEnrollmentsAsync()
    {
        var enrollments = await _enrollmentService.ReadEnrollmentsAsync();
        return Ok(enrollments);
    }

    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateEnrollmentStatusAsync(Guid id, UpdateEnrollmentStatus update)
    {
        var result = await _enrollmentService.UpdateEnrollmentStatus(id, update);
        if (result == false)
        {
            return NotFound();
        }
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEnrollmentAsync(Guid id)
    {
        var result = await _enrollmentService.DeleteEnrollmentAsync(id);
        if (result == false)
        {
            return NotFound();
        }
        return Ok();
    }
}
