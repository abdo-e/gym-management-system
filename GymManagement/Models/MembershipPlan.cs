using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GymManagement.Models
{
    /// <summary>
    /// Represents a membership plan/package that can be assigned to members.
    /// </summary>
    public class MembershipPlan
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public int DurationDays { get; set; }

        [Required]
        public decimal Price { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation property
        public virtual ICollection<Member> Members { get; set; } = new List<Member>();

        /// <summary>
        /// Returns the display text showing name with duration and price.
        /// </summary>
        public string DisplayText => $"{Name} ({DurationDays} days) - ${Price:F2}";

        /// <summary>
        /// Calculates the end date when starting from a given date.
        /// </summary>
        public DateTime CalculateEndDate(DateTime startDate)
        {
            return startDate.AddDays(DurationDays);
        }
    }
}
