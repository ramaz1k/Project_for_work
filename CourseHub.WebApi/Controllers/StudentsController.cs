using Microsoft.AspNetCore.Mvc;
using CourseHub.Applicaion.Services;
using CourseHub.Applicaion.DTOs.Students;
using CourseHub.Domain.Entities;
namespace CourseHub.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]


public class StudentsController : ControllerBase
{
    private readonly IStudentService _studentService;

    public StudentsController(IStudentService studentService)
    {
        _studentService=studentService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync(CreateStudentDto dto)
    {
        var student=await _studentService.CreateAsync(dto);
        return Ok(student);
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAllAsync()
    {
        var students=await _studentService.GetAllAsync();
        return Ok(students);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsync(Guid id)
    {
     var result=await _studentService.DeleteAsync(id);
        if (result == false)
        {
            return NotFound();
        }
        else
        {
            return Ok();
        }
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> UpdateNameAsync(Guid id,UpdateNameDto dto)
    {
        var result= await _studentService.UpdateNameAsync(id,dto);
        if (result == false)
        {
            return NotFound();
        }
        return Ok();
    }
}


