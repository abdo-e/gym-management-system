using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymManagement.Models
{
    /// <summary>
    /// Represents a member's attendance/check-in record.
    /// </summary>
    public class Attendance
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int MemberId { get; set; }

        [ForeignKey("MemberId")]
        public virtual Member? Member { get; set; }

        [Required]
        public DateTime CheckInTime { get; set; } = DateTime.Now;

        public DateTime? CheckOutTime { get; set; }

        /// <summary>
        /// Returns the duration of the visit if checked out, otherwise null.
        /// </summary>
        [NotMapped]
        public TimeSpan? Duration => CheckOutTime.HasValue 
            ? CheckOutTime.Value - CheckInTime 
            : null;

        /// <summary>
        /// Returns a formatted display string for the attendance.
        /// </summary>
        [NotMapped]
        public string DisplayText
        {
            get
            {
                var checkOut = CheckOutTime.HasValue 
                    ? CheckOutTime.Value.ToString("hh:mm tt") 
                    : "Still In";
                return $"{CheckInTime:hh:mm tt} - {checkOut}";
            }
        }
    }
}
