// Helpers/UserHelper.cs
using System.Security.Claims;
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

        public async Task<(User?, string?)> RegisterUserAsync(User user, HttpResponse response)
        {
            var existingUser = await _userDAL.GetUserByEmailAsync(user.Email);
            if (existingUser != null)
                return (null, "A user with this email already exists.");

            var newUser = await _userDAL.AddUserAsync(user);

            // Generate JWT and set cookie
            var token = _jwtService.GenerateJwtToken(newUser);
            _jwtService.SetJwtCookie(response, token);

            return (newUser, token);
        }

        public async Task<(User?, string?)> LoginAsync(string email, string password, HttpResponse response)
        {
            var user = await _userDAL.GetUserByEmailAsync(email);
            if (user == null || user.Password != password)
                return (null, null);

            var token = _jwtService.GenerateJwtToken(user);
            _jwtService.SetJwtCookie(response, token);

            return (user, token);
        }

        public async Task<User?> GetProfileAsync(ClaimsPrincipal userClaims)
        {
            var userIdClaim = userClaims.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdClaim, out var userId)) return null;

            return await _userDAL.GetUserByIdAsync(userId);
        }

        public void Logout(HttpResponse response)
        {
            _jwtService.RemoveJwtCookie(response);
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            return await _userDAL.GetUserByIdAsync(id);
        }
    }
}
