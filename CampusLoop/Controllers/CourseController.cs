using CampusLoop.Models;
using Microsoft.AspNetCore.Mvc;

namespace CampusLoop.Controllers;

[Route("course")]
public class CourseController : Controller
{
    [HttpGet("hello")]
    public IActionResult Index()
    {
        var courses = new List<Course> {
             new() { Cid = 101, Cname = "shravan," },
         new() { Cid = 102, Cname = "shravan," } };
        return View(courses);
    }

}