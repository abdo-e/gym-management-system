using System;
using System.Collections.Generic;
using System.Linq;
using GymManagement.Data;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Services
{
    /// <summary>
    /// Service for tracking member attendance/check-ins.
    /// </summary>
    public class AttendanceService : IAttendanceService
    {
        private readonly GymDbContext _context;

        public AttendanceService(GymDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Attendance> GetAll()
        {
            return _context.Attendances
                .Include(a => a.Member)
                .OrderByDescending(a => a.CheckInTime)
                .ToList();
        }

        public IEnumerable<Attendance> GetByDate(DateTime date)
        {
            return _context.Attendances
                .Include(a => a.Member)
                .Where(a => a.CheckInTime.Date == date.Date)
                .OrderByDescending(a => a.CheckInTime)
                .ToList();
        }

        public IEnumerable<Attendance> GetByDateRange(DateTime startDate, DateTime endDate)
        {
            return _context.Attendances
                .Include(a => a.Member)
                .Where(a => a.CheckInTime.Date >= startDate.Date && a.CheckInTime.Date <= endDate.Date)
                .OrderByDescending(a => a.CheckInTime)
                .ToList();
        }

        public IEnumerable<Attendance> GetByMember(int memberId)
        {
            return _context.Attendances
                .Where(a => a.MemberId == memberId)
                .OrderByDescending(a => a.CheckInTime)
                .ToList();
        }

        public IEnumerable<Attendance> GetLast7Days(int memberId)
        {
            var cutoff = DateTime.Today.AddDays(-7);
            return _context.Attendances
                .Where(a => a.MemberId == memberId && a.CheckInTime.Date >= cutoff)
                .OrderByDescending(a => a.CheckInTime)
                .ToList();
        }

        public IEnumerable<Attendance> GetLast30Days(int memberId)
        {
            var cutoff = DateTime.Today.AddDays(-30);
            return _context.Attendances
                .Where(a => a.MemberId == memberId && a.CheckInTime.Date >= cutoff)
                .OrderByDescending(a => a.CheckInTime)
                .ToList();
        }

        public int GetTodayCheckInCount()
        {
            return _context.Attendances
                .Count(a => a.CheckInTime.Date == DateTime.Today);
        }

        public Attendance? GetById(int id)
        {
            return _context.Attendances
                .Include(a => a.Member)
                .FirstOrDefault(a => a.Id == id);
        }

        /// <summary>
        /// Records a check-in for the specified member.
        /// </summary>
        public Attendance CheckIn(int memberId)
        {
            var attendance = new Attendance
            {
                MemberId = memberId,
                CheckInTime = DateTime.Now
            };

            _context.Attendances.Add(attendance);
            _context.SaveChanges();

            return attendance;
        }

        /// <summary>
        /// Records a check-out for the specified attendance record.
        /// </summary>
        public void CheckOut(int attendanceId)
        {
            var attendance = _context.Attendances.Find(attendanceId);
            if (attendance != null && !attendance.CheckOutTime.HasValue)
            {
                attendance.CheckOutTime = DateTime.Now;
                _context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            var attendance = _context.Attendances.Find(id);
            if (attendance != null)
            {
                _context.Attendances.Remove(attendance);
                _context.SaveChanges();
            }
        }
    }
}
