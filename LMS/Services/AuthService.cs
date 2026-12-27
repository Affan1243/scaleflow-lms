using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using LMS.Data;
using LMS.Models;

namespace LMS.Services
{
    public class AuthService : AuthenticationStateProvider
    {
        private readonly AppDbContext _context;
        private ClaimsPrincipal _currentUser = new ClaimsPrincipal(new ClaimsIdentity());

        public AuthService(AppDbContext context)
        {
            _context = context;
        }

        public override Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            return Task.FromResult(new AuthenticationState(_currentUser));
        }

        public async Task<bool> LoginAsync(string email, string password)
        {
            // PLAIN TEXT check as requested
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email && u.Password == password);

            if (user == null || user.IsBanned) return false;

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString()) // Student, Instructor, or Admin
            };

            var identity = new ClaimsIdentity(claims, "CustomAuth");
            _currentUser = new ClaimsPrincipal(identity);

            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
            return true;
        }

        public async Task<bool> RegisterAsync(User newUser)
        {
            // Check if email already exists
            if (await _context.Users.AnyAsync(u => u.Email == newUser.Email))
                return false;

            // Force registration to only allow Student or Instructor (Admins are seeded)
            if (newUser.Role == UserRole.Admin)
                newUser.Role = UserRole.Student;

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();
            return true;
        }

        public void Logout()
        {
            _currentUser = new ClaimsPrincipal(new ClaimsIdentity());
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        }

        // Returns the full User entity for the currently logged-in user
        public async Task<User?> GetCurrentUserAsync()
        {
            var idClaim = _currentUser.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(idClaim)) return null;
            return await _context.Users.FindAsync(int.Parse(idClaim));
        }

        // Updates Name, Bio, and AvatarUrl then refreshes in-memory claims
        public async Task<bool> UpdateProfileAsync(int userId, string name, string bio, string avatarUrl)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return false;

            user.Name     = name;
            user.Bio      = bio;
            user.AvatarUrl = avatarUrl;
            await _context.SaveChangesAsync();

            // Refresh in-memory claims so navbar name updates immediately
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name,           user.Name),
                new Claim(ClaimTypes.Email,          user.Email),
                new Claim(ClaimTypes.Role,           user.Role.ToString())
            };
            _currentUser = new ClaimsPrincipal(new ClaimsIdentity(claims, "CustomAuth"));
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
            return true;
        }

        // Verifies the old password then sets the new one (plain text, as per project design)
        public async Task<bool> ChangePasswordAsync(int userId, string oldPassword, string newPassword)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null || user.Password != oldPassword) return false;

            user.Password = newPassword;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}