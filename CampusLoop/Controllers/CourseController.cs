using Microsoft.AspNetCore.Mvc;

namespace CampusLoop.Controllers;

[ApiController]
[Route("course")]
public class CourseController : ControllerBase
{
    [HttpGet("hello")]
    public IActionResult Hello()
    {
        return Ok("Hello Course");
    }
}