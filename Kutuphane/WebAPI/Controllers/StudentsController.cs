using Business.Abstract;
using Core.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("RateLimiter")]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _studentService;

    public StudentsController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    [HttpGet("getallStudent")]
    public IActionResult GetAll() => Ok(_studentService.GetAll());

    [HttpGet("getbyid/Student")]
    public IActionResult GetById(int id)
    {
        var result = _studentService.GetById(id);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpPost("addStudent")]
    public IActionResult Add(StudentCreateDto studentDto)
    {
        var result = _studentService.Add(studentDto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

  
    [Authorize(Roles = "Admin")]
    [HttpPut("updateStudent")]
    public IActionResult Update(StudentUpdateDto studentDto)
    {
        var result = _studentService.Update(studentDto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("delete/Student")]
    public IActionResult Delete(int id)
    {
        var result = _studentService.Delete(id);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}