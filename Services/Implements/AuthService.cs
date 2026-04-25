using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Lab06_Avilcape.DTOs.Auth;
using Lab06_Avilcape.Models;
using Lab06_Avilcape.Repository.Implements;
using Microsoft.Extensions.Configuration;

namespace Lab06_Avilcape.Services.Implements
{
    public class AuthService(IUnitOfWork _uow, IConfiguration _config) : IAuthService
    {
        public async Task<string?> Login(LoginRequestDTO dto)
        {
            var users = await _uow.Repository<User>()
                .FindAsync(u => u.Username == dto.Username);

            var user = users.FirstOrDefault();

            if (user == null)
                return null;

            if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return null;

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("id", user.Id.ToString())
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:SecretKey"]!)
            );

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}