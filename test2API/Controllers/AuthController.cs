// Controllers/AuthController.cs
using test2API.Data;
using test2API.Dto.User;
using test2API.Models;
using test2API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace test2API.Controllers;

[Route("api/[controller]")]
[ApiController]
[AllowAnonymous]
public class AuthController(AppDbContext context, TokenService tokenService) : ControllerBase
{
    private readonly PasswordHasher<User> _hasher = new();

    [HttpPost("register")]
    public async Task<IActionResult> Register(UserRegisterDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        if (await context.Users.AnyAsync(u => u.Email == dto.Email))
            return BadRequest("Email already registered");

        var user = new User
        {
            Email = dto.Email,
            Role = dto.Role,
            CompanyName = dto.Role == Role.Empresa ? dto.CompanyName : null
        };

        user.PasswordHash = _hasher.HashPassword(user, dto.Password);
        context.Users.Add(user);
        await context.SaveChangesAsync();
        return Ok();
    }

    [HttpPost("login")]
    public async Task<ActionResult<TokenDto>> Login(UserLoginDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var user = await context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
        if (user == null) return Unauthorized("Invalid credentials");

        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
        if (result == PasswordVerificationResult.Failed)
            return Unauthorized("Invalid credentials");

        return Ok(new TokenDto { Token = tokenService.GenerateToken(user) });
    }
}