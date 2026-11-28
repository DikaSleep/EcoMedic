using EcoMedicApi.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;
using EcoMedicApi.Models;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.ComponentModel.DataAnnotations;

namespace EcoMedicApi.Controllers
{
    [Route("api/v1/auth/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        private readonly EcoContext dbc;
        public AuthController(EcoContext context)
        {
            dbc = context;
        }

        //hash Password]
        private string HashPassword(string password)
        {
            var hash = SHA256.HashData(Encoding.UTF8.GetBytes("password"));

            return Convert.ToHexString(hash).ToLower();
        }

        //generate token jwt

        private string GenarateToken(User user)
        {
            var claims = new[]
            {
                new Claim("userId", user.UserId.ToString()),
                new Claim("email", user.Email),
                new Claim("role", user.Role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("kkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkk"));

            var creadentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(claims: claims, expires: DateTime.Now.AddDays(7), signingCredentials: creadentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        [HttpPost("Login")]
        public IActionResult Login(login result)
        {
            var Hash = HashPassword(result.password);

            var user = dbc.Users.FirstOrDefault(u => u.Email == result.email && u.PasswordHash == Hash);

            if (user == null)
            {
                return Unauthorized("User not Found");
            }

            var token = GenarateToken(user);

            return Ok(user);
        }

        //dto
        public class login
        {
            [Required] public string email { get; set; }
            [Required] public string password { get; set; }
        }
    }
}
