// Services/TokenService.cs (igual a tu profe, cambiando namespace)
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using test2API.Models;
using Microsoft.IdentityModel.Tokens;

namespace test2API.Services
{
    public class TokenService(IConfiguration config)
    {
        public string GenerateToken(User user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}