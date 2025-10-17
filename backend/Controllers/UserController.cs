// Controllers/UserController.cs
using backend.Helpers;
using backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserHelper _userHelper;

        public UserController(UserHelper userHelper)
        {
            _userHelper = userHelper;
        }

        // ------------------ Register ------------------

        [HttpPost("create")]
        public async Task<ActionResult> CreateUserProfile([FromBody] RegisterDto registerDto)
        {
            if (registerDto == null)
                return BadRequest(new { message = "User data cannot be empty." });

            var (newUser, token) = await _userHelper.RegisterUserAsync(registerDto, Response);

            if (newUser == null)
                return Conflict(new { message = token });

            return CreatedAtAction(nameof(GetUserById), new { id = newUser.Id }, new
            {
                newUser.Id,
                newUser.Name,
                newUser.Email,
                token
            });
        }



        // ------------------ Login ------------------
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginUser)
        {
            if (loginUser == null || string.IsNullOrEmpty(loginUser.Email) || string.IsNullOrEmpty(loginUser.Password))
                return BadRequest(new { message = "Email and password are required" });

            var (user, token) = await _userHelper.LoginAsync(loginUser.Email, loginUser.Password, Response);
            if (user == null) return Unauthorized(new { message = "Invalid credentials" });

            return Ok(new
            {
                user.Id,
                user.Name,
                user.Email,
                token
            });
        }

        // ------------------ Logout ------------------
        [HttpPost("logout")]
        public IActionResult Logout()
        {
            _userHelper.Logout(Response);
            return Ok(new { message = "Logged out successfully." });
        }

        // ------------------ Get Profile ------------------
        [HttpGet("profile")]
        [Authorize]
        public async Task<IActionResult> GetProfile()
        {
            var user = await _userHelper.GetProfileAsync(User);
            if (user == null) return Unauthorized();

            return Ok(new { user.Id, user.Name, user.Email });
        }

        // ------------------ Get User by ID ------------------
        [HttpGet("{id:int}")]
        public async Task<ActionResult<User>> GetUserById(int id)
        {
            var user = await _userHelper.GetUserByIdAsync(id);
            if (user == null) return NotFound();
            return user;
        }
    }
}
