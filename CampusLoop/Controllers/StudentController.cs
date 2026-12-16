using Microsoft.AspNetCore.Mvc;

namespace CampusLoop.Controllers;

[ApiController]
[Route("student")]
public class StudentController : ControllerBase
{
    // Input from the route: /student/greet/Ravi
    [HttpGet("greet/{name}")]
    public IActionResult Greet(string name)
    {
        return Ok($"Hello, {name}!");
    }

    // Input from the query string: /student/result?marks=75
    [HttpGet("result")]
    public IActionResult Result(int marks)
    {
        if (marks < 0 || marks > 100)
            return BadRequest("Marks must be between 0 and 100");

        string status = marks >= 40 ? "Pass" : "Fail";
        return Ok(new { Marks = marks, Status = status });
    }
}