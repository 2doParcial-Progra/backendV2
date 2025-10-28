// Dto/User/UserRegisterDto.cs
using System.ComponentModel.DataAnnotations;
using test2API.Models;

namespace test2API.Dto.User
{
    public class UserRegisterDto
    {
        [Required, EmailAddress] public string Email { get; set; } = null!;
        [Required, MinLength(6)] public string Password { get; set; } = null!;
        [Required] public Role Role { get; set; } = Role.Cliente;
        [MaxLength(120)] public string? CompanyName { get; set; } // si Role=Empresa
    }
}