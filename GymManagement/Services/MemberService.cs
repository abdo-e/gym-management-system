using System;
using System.Collections.Generic;
using System.Linq;
using GymManagement.Data;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Services
{
    /// <summary>
    /// Service for managing gym members.
    /// </summary>
    public class MemberService : IMemberService
    {
        private readonly GymDbContext _context;

        public MemberService(GymDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Member> GetAll()
        {
            return _context.Members
                .Include(m => m.MembershipPlan)
                .OrderBy(m => m.FullName)
                .ToList();
        }

        public IEnumerable<Member> Search(string searchText, string? statusFilter = null, int? planFilter = null, string? genderFilter = null)
        {
            var query = _context.Members.Include(m => m.MembershipPlan).AsQueryable();

            // Text search
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                searchText = searchText.ToLower();
                query = query.Where(m =>
                    m.FullName.ToLower().Contains(searchText) ||
                    (m.Phone != null && m.Phone.Contains(searchText)) ||
                    (m.Email != null && m.Email.ToLower().Contains(searchText)));
            }

            // Status filter
            if (!string.IsNullOrWhiteSpace(statusFilter) && statusFilter != "All")
            {
                query = query.Where(m => m.PaymentStatus == statusFilter);
            }

            // Plan filter
            if (planFilter.HasValue && planFilter.Value > 0)
            {
                query = query.Where(m => m.MembershipPlanId == planFilter.Value);
            }

            // Gender filter
            if (!string.IsNullOrWhiteSpace(genderFilter) && genderFilter != "All")
            {
                query = query.Where(m => m.Gender == genderFilter);
            }

            return query.OrderBy(m => m.FullName).ToList();
        }

        public Member? GetById(int id)
        {
            return _context.Members
                .Include(m => m.MembershipPlan)
                .Include(m => m.Payments)
                .Include(m => m.Attendances)
                .FirstOrDefault(m => m.Id == id);
        }

        public Member? GetByPhone(string phone)
        {
            return _context.Members
                .Include(m => m.MembershipPlan)
                .FirstOrDefault(m => m.Phone == phone);
        }

        public Member? GetByEmail(string email)
        {
            return _context.Members
                .Include(m => m.MembershipPlan)
                .FirstOrDefault(m => m.Email != null && m.Email.ToLower() == email.ToLower());
        }

        public IEnumerable<Member> GetExpiringMembers(int withinDays = 7)
        {
            var cutoffDate = DateTime.Today.AddDays(withinDays);
            return _context.Members
                .Include(m => m.MembershipPlan)
                .Where(m => m.EndDate != null && 
                           m.EndDate.Value.Date >= DateTime.Today && 
                           m.EndDate.Value.Date <= cutoffDate)
                .OrderBy(m => m.EndDate)
                .ToList();
        }

        public IEnumerable<Member> GetExpiredMembers()
        {
            return _context.Members
                .Include(m => m.MembershipPlan)
                .Where(m => m.EndDate != null && m.EndDate.Value.Date < DateTime.Today)
                .OrderByDescending(m => m.EndDate)
                .ToList();
        }

        public int GetActiveMemberCount()
        {
            return _context.Members
                .Count(m => m.EndDate != null && m.EndDate.Value.Date >= DateTime.Today);
        }

        public void Add(Member member)
        {
            member.CreatedAt = DateTime.Now;
            _context.Members.Add(member);
            _context.SaveChanges();
        }

        public void Update(Member member)
        {
            var existing = _context.Members.Find(member.Id);
            if (existing != null)
            {
                _context.Entry(existing).CurrentValues.SetValues(member);
                _context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            var member = _context.Members.Find(id);
            if (member != null)
            {
                _context.Members.Remove(member);
                _context.SaveChanges();
            }
        }
    }
}
