using System;
using System.Collections.Generic;
using System.Linq;
using GymManagement.Data;
using GymManagement.Models;

namespace GymManagement.Services
{
    /// <summary>
    /// Service for managing membership plans.
    /// </summary>
    public class MembershipPlanService : IMembershipPlanService
    {
        private readonly GymDbContext _context;

        public MembershipPlanService(GymDbContext context)
        {
            _context = context;
        }

        public IEnumerable<MembershipPlan> GetAll()
        {
            return _context.MembershipPlans
                .AsEnumerable()
                .OrderBy(p => p.DurationDays)
                .ThenBy(p => p.Price)
                .ToList();
        }

        public IEnumerable<MembershipPlan> GetActive()
        {
            return _context.MembershipPlans
                .Where(p => p.IsActive)
                .AsEnumerable()
                .OrderBy(p => p.DurationDays)
                .ThenBy(p => p.Price)
                .ToList();
        }

        public MembershipPlan? GetById(int id)
        {
            return _context.MembershipPlans.Find(id);
        }

        public void Add(MembershipPlan plan)
        {
            plan.CreatedAt = DateTime.Now;
            _context.MembershipPlans.Add(plan);
            _context.SaveChanges();
        }

        public void Update(MembershipPlan plan)
        {
            var existing = _context.MembershipPlans.Find(plan.Id);
            if (existing != null)
            {
                _context.Entry(existing).CurrentValues.SetValues(plan);
                _context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            var plan = _context.MembershipPlans.Find(id);
            if (plan != null)
            {
                // Soft delete - just mark as inactive
                plan.IsActive = false;
                _context.SaveChanges();
            }
        }
    }
}
