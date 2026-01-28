using System;
using System.Collections.Generic;
using System.Linq;
using GymManagement.Data;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Services
{
    public class MeasurementService : IMeasurementService
    {
        private readonly GymDbContext _context;

        public MeasurementService(GymDbContext context)
        {
            _context = context;
        }

        public IEnumerable<MemberMeasurement> GetForMember(int memberId)
        {
            return _context.MemberMeasurements
                .Where(m => m.MemberId == memberId)
                .OrderByDescending(m => m.Date)
                .ToList();
        }

        public MemberMeasurement? GetById(int id)
        {
            return _context.MemberMeasurements.Find(id);
        }

        public void Add(MemberMeasurement measurement)
        {
            measurement.CreatedAt = DateTime.Now;
            _context.MemberMeasurements.Add(measurement);
            _context.SaveChanges();
        }

        public void Update(MemberMeasurement measurement)
        {
            var existing = _context.MemberMeasurements.Find(measurement.Id);
            if (existing != null)
            {
                _context.Entry(existing).CurrentValues.SetValues(measurement);
                _context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            var measurement = _context.MemberMeasurements.Find(id);
            if (measurement != null)
            {
                _context.MemberMeasurements.Remove(measurement);
                _context.SaveChanges();
            }
        }

        public IEnumerable<MemberMeasurement> GetLatestMeasurements(int memberId, int count = 10)
        {
            return _context.MemberMeasurements
                .Where(m => m.MemberId == memberId)
                .OrderByDescending(m => m.Date)
                .Take(count)
                .ToList()
                .OrderBy(m => m.Date); // Re-order for charting (chronological)
        }

        public MemberMeasurement? GetPreviousMeasurement(int memberId, DateTime currentMeasurementDate)
        {
            return _context.MemberMeasurements
                .Where(m => m.MemberId == memberId && m.Date < currentMeasurementDate)
                .OrderByDescending(m => m.Date)
                .FirstOrDefault();
        }
    }
}
