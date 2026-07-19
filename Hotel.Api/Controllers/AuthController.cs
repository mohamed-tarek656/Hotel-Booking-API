using Hotel.Api.Dtos.AuthDtos;
using Hotel.core.Entities.Products;
using Hotel.core.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Hotel.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IunotofWork _unitOfWork;

        private readonly IConfiguration _configuration;

        public AuthController(
            IunotofWork unitOfWork,
            IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;

            _configuration = configuration;
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var users = await _unitOfWork.User.GetAllAsync();

            var existingUser = users
                .FirstOrDefault(x => x.Email == dto.Email);

            if (existingUser != null)
                return BadRequest("Email Already Exists");

            var user = new User
            {
                Name = dto.Name,

                Email = dto.Email,

                Password = dto.Password,

                Role = "User"
            };

            await _unitOfWork.User.AddAsync(user);

            return Ok("Register Success");
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var users = await _unitOfWork.User.GetAllAsync();

            var user = users.FirstOrDefault(x =>
                x.Email == dto.Email &&
                x.Password == dto.Password);

            if (user == null)
                return Unauthorized("Invalid Email Or Password");

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.id.ToString()),

                new Claim(ClaimTypes.Name, user.Name),

                new Claim(ClaimTypes.Email, user.Email),

                new Claim(ClaimTypes.Role, user.Role)
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["JWT:Key"]));

            var creds = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["JWT:Issuer"],

                audience: _configuration["JWT:Audience"],

                claims: claims,

                expires: DateTime.Now.AddDays(
                    Convert.ToDouble(
                        _configuration["JWT:DurationInDays"])),

                signingCredentials: creds
            );

            var tokenString = new JwtSecurityTokenHandler()
                .WriteToken(token);

            return Ok(new
            {
                token = tokenString,

                userId = user.id,

                email = user.Email,

                name = user.Name
            });
        }
    }
}
