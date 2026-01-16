using System;
using System.Collections.Generic;
using System.Linq;
using GymManagement.Data;
using GymManagement.Models;
using BCrypt.Net;

namespace GymManagement.Services
{
    /// <summary>
    /// Service for managing admin accounts with BCrypt password hashing.
    /// </summary>
    public class AdminService : IAdminService
    {
        private readonly GymDbContext _context;

        public AdminService(GymDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Admin> GetAll()
        {
            return _context.Admins
                .OrderBy(a => a.Username)
                .ToList();
        }

        public IEnumerable<Admin> GetActive()
        {
            return _context.Admins
                .Where(a => a.IsActive)
                .OrderBy(a => a.Username)
                .ToList();
        }

        public Admin? GetById(int id)
        {
            return _context.Admins.Find(id);
        }

        public Admin? GetByUsername(string username)
        {
            return _context.Admins
                .FirstOrDefault(a => a.Username.ToLower() == username.ToLower());
        }

        /// <summary>
        /// Adds a new admin with BCrypt password hashing.
        /// </summary>
        public void Add(Admin admin, string password)
        {
            admin.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
            admin.CreatedAt = DateTime.Now;
            _context.Admins.Add(admin);
            _context.SaveChanges();
        }

        public void Update(Admin admin)
        {
            var existing = _context.Admins.Find(admin.Id);
            if (existing != null)
            {
                existing.Username = admin.Username;
                existing.FullName = admin.FullName;
                existing.Role = admin.Role;
                existing.IsActive = admin.IsActive;
                _context.SaveChanges();
            }
        }

        /// <summary>
        /// Updates an admin's password with BCrypt hashing.
        /// </summary>
        public void UpdatePassword(int adminId, string newPassword)
        {
            var admin = _context.Admins.Find(adminId);
            if (admin != null)
            {
                admin.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
                _context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            var admin = _context.Admins.Find(id);
            if (admin != null)
            {
                // Soft delete - mark as inactive
                admin.IsActive = false;
                _context.SaveChanges();
            }
        }
    }
}
