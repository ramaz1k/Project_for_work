using Microsoft.AspNetCore.Mvc;
using CourseHub.Applicaion.Services;
using CourseHub.Applicaion.DTOs.Students;
using CourseHub.Domain.Entities;
using CourseHub.Applicaion.DTOs.Courses;

namespace CourseHub.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CourseController : ControllerBase
{
    private readonly ICourseService _courseservice;
    public CourseController(ICourseService courseService)
    {
        _courseservice = courseService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateCourseAsync(CreateCourse dto)
    {
        var course = await _courseservice.CreateCourseAsync(dto);
        return Ok(course);

    }
    [HttpGet]
    public async Task<IActionResult> GetCourseAsync()
    {
        var courses = await _courseservice.GetCoursesAsync();
        return Ok(courses);
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult>DeleteCourseAsync(Guid id)
    {
        var course=await _courseservice.DeleteCourseAsync(id);
        if (course == false)
        {
            return NotFound();
        }
        else
        {
            return Ok();
        }

    }
    [HttpPatch("{id}")]
    public async Task<IActionResult> UpdateCourseName(Guid id,string newName)
    {
        var result=await _courseservice.UpdateNameAsync(id,newName);
        if (result == false)
        {
            return NotFound();
        }
        else return Ok();
    }
}
