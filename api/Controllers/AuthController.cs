using Microsoft.AspNetCore.Mvc;
using api.Models;
using api.Data;

namespace api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("register")]
        public IActionResult Register(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();

            return Ok("User saved in DB");
        }

        [HttpPost("login")]
        public IActionResult Login(User loginUser)
        {
            var user = _context.Users.FirstOrDefault(x =>
                x.Email == loginUser.Email &&
                x.Password == loginUser.Password);

            if (user == null)
                return Unauthorized("Wrong login");

            return Ok(new { message = "Login success", username = user.Username });
        }
    }
}