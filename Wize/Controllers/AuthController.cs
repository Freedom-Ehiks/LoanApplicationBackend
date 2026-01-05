using AfricanCultureAPI.Handler;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wize.DataContext;
using Wize.Model.Auth;
using Wize.Model.User.cs;
using Wize.Services.AuthServices;

namespace Wize.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<AuthController> _logger;
        private readonly JwtService _jwtService;

        public AuthController(AppDbContext context, ILogger<AuthController> logger, JwtService jwtService)
        {
            _context = context;
            _logger = logger;
            _jwtService = jwtService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == id);

            if (user == null)
                return NotFound(); // 404 if user is not found

            return Ok(user); // 200 with user data
        }


        [HttpPost]
        public async Task<IActionResult> Create([FromBody] User user)
        {
            if (string.IsNullOrEmpty(user.FullName) ||
                string.IsNullOrEmpty(user.Email) ||
                string.IsNullOrEmpty(user.Password))
            {
                return BadRequest("FullName, Email, and Password are required.");
            }

            user.Password = PasswordHashHandler.HashPassword(user.Password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }


        [HttpPut]
        public async Task<IActionResult> Update([FromBody] User userAccount)
        {
            if (userAccount.Id == 0 ||
                string.IsNullOrWhiteSpace(userAccount.FullName))
            {
                return BadRequest("Invalid data.");
            }

            var existingUser = await _context.Users.FirstOrDefaultAsync(x => x.Id == userAccount.Id);
            if (existingUser == null)
                return NotFound("User not found.");

            existingUser.FullName = userAccount.FullName;

            if (!string.IsNullOrWhiteSpace(userAccount.Password))
            {
                existingUser.Password = PasswordHashHandler.HashPassword(userAccount.Password);
            }

            await _context.SaveChangesAsync();
            return Ok(existingUser);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestModel model)
        {
            var result = await _jwtService.Authenticate(model);
            if (result == null)
                return Unauthorized("Invalid username or password.");

            return Ok(result);
        }
    }
}
