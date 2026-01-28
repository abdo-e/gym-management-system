using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymManagement.Models
{
    /// <summary>
    /// Represents physical measurements for a member at a specific point in time.
    /// </summary>
    public class MemberMeasurement
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int MemberId { get; set; }

        [ForeignKey("MemberId")]
        public virtual Member Member { get; set; } = null!;

        [Required]
        public DateTime Date { get; set; } = DateTime.Today;

        public double? Weight { get; set; } // in kg
        public double? BodyFatPercentage { get; set; }
        
        // Circumferences (all in cm)
        public double? Chest { get; set; }
        public double? Waist { get; set; }
        public double? Hips { get; set; }
        public double? LeftArm { get; set; }
        public double? RightArm { get; set; }
        public double? LeftThigh { get; set; }
        public double? RightThigh { get; set; }

        [MaxLength(500)]
        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
