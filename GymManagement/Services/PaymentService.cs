using System;
using System.Collections.Generic;
using System.Linq;
using GymManagement.Data;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Services
{
    /// <summary>
    /// Service for managing payments with auto-renewal functionality.
    /// </summary>
    public class PaymentService : IPaymentService
    {
        private readonly GymDbContext _context;

        public PaymentService(GymDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Payment> GetAll()
        {
            return _context.Payments
                .Include(p => p.Member)
                .OrderByDescending(p => p.PaymentDate)
                .ToList();
        }

        public IEnumerable<Payment> GetByMember(int memberId)
        {
            return _context.Payments
                .Where(p => p.MemberId == memberId)
                .OrderByDescending(p => p.PaymentDate)
                .ToList();
        }

        public IEnumerable<Payment> GetByDateRange(DateTime startDate, DateTime endDate)
        {
            return _context.Payments
                .Include(p => p.Member)
                .Where(p => p.PaymentDate.Date >= startDate.Date && p.PaymentDate.Date <= endDate.Date)
                .OrderByDescending(p => p.PaymentDate)
                .ToList();
        }

        public decimal GetMonthlyRevenue(int year, int month)
        {
            return _context.Payments
                .Where(p => p.PaymentDate.Year == year && p.PaymentDate.Month == month)
                .Select(p => p.Amount)
                .AsEnumerable()
                .Sum();
        }

        public decimal GetTotalRevenue()
        {
            return _context.Payments
                .Select(p => p.Amount)
                .AsEnumerable()
                .Sum();
        }

        public Payment? GetById(int id)
        {
            return _context.Payments
                .Include(p => p.Member)
                .FirstOrDefault(p => p.Id == id);
        }

        public void Add(Payment payment)
        {
            payment.CreatedAt = DateTime.Now;
            _context.Payments.Add(payment);
            _context.SaveChanges();
        }

        public void Update(Payment payment)
        {
            var existing = _context.Payments.Find(payment.Id);
            if (existing != null)
            {
                _context.Entry(existing).CurrentValues.SetValues(payment);
                _context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            var payment = _context.Payments.Find(id);
            if (payment != null)
            {
                _context.Payments.Remove(payment);
                _context.SaveChanges();
            }
        }

        /// <summary>
        /// Records a payment and optionally renews/extends the membership.
        /// If a new plan is specified, assigns it and calculates the new end date.
        /// Otherwise, extends the current membership from the current end date or today.
        /// </summary>
        public void RecordPaymentAndRenew(int memberId, decimal amount, string paymentMethod, int? newPlanId = null)
        {
            var member = _context.Members.Include(m => m.MembershipPlan).FirstOrDefault(m => m.Id == memberId);
            if (member == null) return;

            // Record the payment
            var payment = new Payment
            {
                MemberId = memberId,
                Amount = amount,
                PaymentDate = DateTime.Now,
                PaymentMethod = paymentMethod,
                CreatedAt = DateTime.Now
            };
            _context.Payments.Add(payment);

            // Update membership
            if (newPlanId.HasValue)
            {
                var plan = _context.MembershipPlans.Find(newPlanId.Value);
                if (plan != null)
                {
                    member.MembershipPlanId = plan.Id;
                    member.StartDate = DateTime.Today;
                    member.EndDate = plan.CalculateEndDate(DateTime.Today);
                }
            }
            else if (member.MembershipPlan != null)
            {
                // Extend from current end date (if still active) or from today
                var startFrom = member.EndDate.HasValue && member.EndDate.Value >= DateTime.Today
                    ? member.EndDate.Value
                    : DateTime.Today;
                member.EndDate = member.MembershipPlan.CalculateEndDate(startFrom);
            }

            member.PaymentStatus = "Paid";
            _context.SaveChanges();
        }
    }
}
