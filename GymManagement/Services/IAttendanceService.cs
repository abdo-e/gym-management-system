using System;
using System.Collections.Generic;
using GymManagement.Models;

namespace GymManagement.Services
{
    /// <summary>
    /// Interface for attendance tracking operations.
    /// </summary>
    public interface IAttendanceService
    {
        IEnumerable<Attendance> GetAll();
        IEnumerable<Attendance> GetByDate(DateTime date);
        IEnumerable<Attendance> GetByDateRange(DateTime startDate, DateTime endDate);
        IEnumerable<Attendance> GetByMember(int memberId);
        IEnumerable<Attendance> GetLast7Days(int memberId);
        IEnumerable<Attendance> GetLast30Days(int memberId);
        int GetTodayCheckInCount();
        Attendance? GetById(int id);
        Attendance CheckIn(int memberId);
        void CheckOut(int attendanceId);
        void Delete(int id);
    }
}
