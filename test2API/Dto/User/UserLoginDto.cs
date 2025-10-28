// Dto/User/UserLoginDto.cs
using System.ComponentModel.DataAnnotations;

namespace test2API.Dto.User
{
    public class UserLoginDto
    {
        [Required, EmailAddress] public string Email { get; set; } = null!;
        [Required] public string Password { get; set; } = null!;
    }
}