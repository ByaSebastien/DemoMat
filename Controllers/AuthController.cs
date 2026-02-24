using DemoMat.Datas.Contexts;
using DemoMat.Entities;
using DemoMat.Models.Dtos;
using DemoMat.Models.Forms;
using DemoMat.Models.Mappers;
using DemoMat.Utils;
using Isopoh.Cryptography.Argon2;
using Microsoft.AspNetCore.Mvc;

namespace DemoMat.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly DemoMatContext _context;
        private readonly JwtUtils _jwtUtils;

        public AuthController(DemoMatContext context, JwtUtils jwtUtils)
        {
            _context = context;
            _jwtUtils = jwtUtils;
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterForm form)
        {
            User user = form.ToEntity();
            user.Password = Argon2.Hash(form.Password);
            user.Role = UserRole.User;
            _context.Users.Add(user);
            _context.SaveChanges();
            return Ok();
        }

        [HttpPost("login")]
        public ActionResult<UserTokenDto> Login([FromBody] LoginForm form)
        {
            User? user = _context.Users.FirstOrDefault(u => u.Username == form.Login || u.Email == form.Login);
            if (user == null)
            {
                return NotFound("User not found");
            }
            if (!Argon2.Verify(user.Password, form.Password))
            {
                return BadRequest("Wrong password");
            }
            UserDto dto = user.ToDto();

            string token = _jwtUtils.GenerateToken(user);

            return Ok(new UserTokenDto(dto, token));
        }
    }
}
