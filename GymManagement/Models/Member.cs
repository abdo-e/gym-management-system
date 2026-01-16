using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymManagement.Models
{
    /// <summary>
    /// Represents a gym member with their personal and membership information.
    /// </summary>
    public class Member
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        public int? Age { get; set; }

        [MaxLength(20)]
        public string? Gender { get; set; }

        [MaxLength(20)]
        public string? Phone { get; set; }

        [MaxLength(100)]
        [EmailAddress]
        public string? Email { get; set; }

        public int? MembershipPlanId { get; set; }

        [ForeignKey("MembershipPlanId")]
        public virtual MembershipPlan? MembershipPlan { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        [MaxLength(20)]
        public string PaymentStatus { get; set; } = "Pending";

        [MaxLength(500)]
        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        // Navigation properties
        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
        public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();

        /// <summary>
        /// Calculates the remaining days of membership.
        /// Returns 0 if membership has expired or no end date is set.
        /// </summary>
        [NotMapped]
        public int RemainingDays
        {
            get
            {
                if (EndDate == null) return 0;
                var days = (EndDate.Value.Date - DateTime.Today).Days;
                return days > 0 ? days : 0;
            }
        }

        /// <summary>
        /// Indicates if the membership is currently active (not expired).
        /// </summary>
        [NotMapped]
        public bool IsMembershipActive => RemainingDays > 0;

        /// <summary>
        /// Indicates if the membership is expiring within 7 days.
        /// </summary>
        [NotMapped]
        public bool IsExpiringSoon => RemainingDays > 0 && RemainingDays <= 7;
    }
}
