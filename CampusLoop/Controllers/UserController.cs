using CampusLoop.DTOs;
using CampusLoop.Models;
using CampusLoop.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace CampusLoop.Controlelrs;

using Microsoft.AspNetCore.Identity;
[ApiController]
[Route("user")]
public class UserController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(AppDbContext db)
    {
        var users = await db.Users
            .AsNoTracking()
            .OrderBy(u => u.Username)
            .Select(u => new CreateUserResponse(u.Id, u.Username, u.Role, u.CreatedAt))
            .ToListAsync();

        return Ok(users);
    }
    [HttpPost]
    public async Task<IActionResult> CreateUser(CreateUserRequest user, AppDbContext db)
    {
        var newUser = new User { Username = user.Username, PasswordHash = user.PasswordHash, Role = "admin" };
        newUser.PasswordHash = new PasswordHasher<User>().HashPassword(newUser, user.PasswordHash);

        db.Users.Add(newUser);
        await db.SaveChangesAsync();
        var response = new CreateUserResponse(newUser.Id, newUser.Username, newUser.Role, newUser.CreatedAt);

        return Ok(response);
    }
}