using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using backend.DAL;
using backend.Models;
using backend.Services;

namespace backend.Helpers
{
    public class UserHelper
    {
        private readonly UserDAL _userDAL;
        private readonly JwtService _jwtService;

        public UserHelper(UserDAL userDAL, JwtService jwtService)
        {
            _userDAL = userDAL;
            _jwtService = jwtService;
        }

        // ------------------ Register User ------------------
       public async Task<(User?, string?)> RegisterUserAsync(RegisterDto dto, HttpResponse response)
{
    // Check if email already exists
    var existingUser = await _userDAL.GetUserByEmailAsync(dto.Email);
    if (existingUser != null)
        return (null, "A user with this email already exists.");

    // Map DTO to User
    var newUser = new User
    {
        Name = dto.Name,
        Email = dto.Email,
        PasswordHash = HashPassword(dto.Password) // hash plain password
    };

    // Save user
    var savedUser = await _userDAL.AddUserAsync(newUser);

    // Generate JWT and set cookie
    var token = _jwtService.GenerateJwtToken(savedUser);
    _jwtService.SetJwtCookie(response, token);

    return (savedUser, token);
}

        // ------------------ Login ------------------
        public async Task<(User?, string?)> LoginAsync(string email, string password, HttpResponse response)
        {
            var user = await _userDAL.GetUserByEmailAsync(email);
            if (user == null)
                return (null, null);

            // Compare hashed password
            if (user.PasswordHash != HashPassword(password))
                return (null, null);

            var token = _jwtService.GenerateJwtToken(user);
            _jwtService.SetJwtCookie(response, token);

            return (user, token);
        }

        // ------------------ Get Profile ------------------
        public async Task<User?> GetProfileAsync(ClaimsPrincipal userClaims)
        {
            var userIdClaim = userClaims.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdClaim, out var userId)) return null;

            return await _userDAL.GetUserByIdAsync(userId);
        }

        // ------------------ Logout ------------------
        public void Logout(HttpResponse response)
        {
            _jwtService.RemoveJwtCookie(response);
        }

        // ------------------ Get User by Id ------------------
        public async Task<User?> GetUserByIdAsync(int id)
        {
            return await _userDAL.GetUserByIdAsync(id);
        }

        // ------------------ Hash Password ------------------
        private string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}
