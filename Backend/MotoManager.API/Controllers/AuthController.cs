using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using MotoManager.BLL;
using System.Security.Claims;
using System.Threading.Tasks;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace MotoManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        private readonly IConfiguration _Configuration;

        private readonly string jwtKey;
        private readonly string issuer;
        private readonly string audience;
        private readonly int expiryMinutes;

        public AuthController(IConfiguration configuration)
        {
            _Configuration = configuration;

            jwtKey = _Configuration["jwt:Key"];
            issuer = _Configuration["jwt:Issuer"];
            audience = _Configuration["jwt:Audience"];
            expiryMinutes = _Configuration.GetValue<int>("jwt:ExpiryMinutes");
        }


        [HttpPost("Login",Name = "Login")]

        public async Task<IActionResult> Login([FromBody] MotoManager.DAL.DTOs.LoginDTO.LoginRequest loginRequest)
        {


            var User = await Users.LoginRequest(loginRequest.UserInput.Trim());
            if (User == null || !BCrypt.Net.BCrypt.Verify(loginRequest.PasswordHash, User.PasswordHash))
                return Unauthorized("Invalid credentials");

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, User.UserID.ToString()),

                new Claim(ClaimTypes.Name, User.UserName),

                new Claim(ClaimTypes.Role, User.RoleName),

                new Claim(ClaimTypes.Email, User.Email),
                new Claim("PersonID", User.PersonID.ToString())
            }; 

            var Key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));

            var creds = new SigningCredentials(Key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.Now.AddMinutes(expiryMinutes),
                signingCredentials: creds
            );

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token)
            });
        }

    }
}
