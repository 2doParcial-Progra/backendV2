// Controllers/UsersController.cs
using System.Security.Claims;
using test2API.Data;
using test2API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace test2API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class UsersController(AppDbContext context) : ControllerBase
{
    [HttpGet("me")]
    public async Task<ActionResult<object>> Me()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var user = await context.Users
            .Where(u => u.Id == userId)
            .Select(u => new
            {
                u.Id,
                u.Email,
                u.Role,
                u.CompanyName
            })
            .FirstOrDefaultAsync();

        return user is null ? NotFound() : Ok(user);
    }
}