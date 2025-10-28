// Models/User.cs
using System.ComponentModel.DataAnnotations;

namespace test2API.Models
{
    public class User
    {
        [Key] public int Id { get; set; }

        [Required, EmailAddress] public string Email { get; set; } = null!;

        [Required, MinLength(6)] public string PasswordHash { get; set; } = null!;

        [Required] public Role Role { get; set; }

        // Si el usuario es Empresa, opcionalmente guarda nombre de empresa
        [MaxLength(120)] public string? CompanyName { get; set; }
    }
}