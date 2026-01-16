using System;
using System.Linq;
using GymManagement.Data;
using GymManagement.Models;
using BCrypt.Net;

namespace GymManagement.Services
{
    /// <summary>
    /// Service for handling user authentication with BCrypt password hashing.
    /// </summary>
    public class AuthenticationService : IAuthenticationService
    {
        private readonly GymDbContext _context;
        private Admin? _currentUser;

        public AuthenticationService(GymDbContext context)
        {
            _context = context;
        }

        public Admin? CurrentUser => _currentUser;
        public bool IsAuthenticated => _currentUser != null;
        public bool IsAdmin => _currentUser?.Role == AdminRoles.Admin;

        /// <summary>
        /// Attempts to log in with the given credentials.
        /// </summary>
        /// <returns>True if login successful, false otherwise.</returns>
        public bool Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return false;

            var admin = _context.Admins
                .FirstOrDefault(a => a.Username.ToLower() == username.ToLower() && a.IsActive);

            if (admin == null)
                return false;

            // Verify password using BCrypt
            if (!BCrypt.Net.BCrypt.Verify(password, admin.PasswordHash))
                return false;

            // Update last login time
            admin.LastLoginAt = DateTime.Now;
            _context.SaveChanges();

            _currentUser = admin;
            return true;
        }

        /// <summary>
        /// Logs out the current user.
        /// </summary>
        public void Logout()
        {
            _currentUser = null;
        }
    }
}
