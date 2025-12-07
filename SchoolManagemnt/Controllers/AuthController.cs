using Microsoft.AspNetCore.Mvc;
using SchoolManagemnt.Model;
using SchoolManagemnt.Service;

namespace SchoolManagemnt.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly JwtService _jwt;

        // Demo users — in real project use database
        private List<User> Users = new()
        {
            new User { Email="admin@gmail.com", Password="admin123", Role="Admin" },
            new User { Email="teacher@gmail.com", Password="teach123", Role="Teacher" },
            new User { Email="student@gmail.com", Password="stud123", Role="Student" },
        };

        public AuthController(JwtService jwt)
        {
            _jwt = jwt;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDTO dto)
        {
            var user = Users.FirstOrDefault(x => x.Email == dto.Email && x.Password == dto.Password);

            if (user == null)
                return Unauthorized("Invalid credentials");

            string token = _jwt.GenerateToken(user.Email, user.Role);

            return Ok(new { token });
        }
    }
}
