using System;
using System.ComponentModel.DataAnnotations;

namespace GymManagement.Models
{
    /// <summary>
    /// Represents an administrator user who can manage the gym system.
    /// </summary>
    public class Admin
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? FullName { get; set; }

        [Required]
        [MaxLength(20)]
        public string Role { get; set; } = "Staff";

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? LastLoginAt { get; set; }

        /// <summary>
        /// Checks if this admin has the Admin role (full access).
        /// </summary>
        public bool IsAdmin => Role == "Admin";

        /// <summary>
        /// Checks if this admin has at least Staff level access.
        /// </summary>
        public bool IsStaff => Role == "Staff" || Role == "Admin";
    }

    /// <summary>
    /// Defines the available roles in the system.
    /// </summary>
    public static class AdminRoles
    {
        public const string Admin = "Admin";
        public const string Staff = "Staff";

        public static string[] AllRoles => new[] { Admin, Staff };
    }
}
