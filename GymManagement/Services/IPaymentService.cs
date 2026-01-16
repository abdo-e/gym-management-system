using System;
using System.Collections.Generic;
using GymManagement.Models;

namespace GymManagement.Services
{
    /// <summary>
    /// Interface for payment management operations.
    /// </summary>
    public interface IPaymentService
    {
        IEnumerable<Payment> GetAll();
        IEnumerable<Payment> GetByMember(int memberId);
        IEnumerable<Payment> GetByDateRange(DateTime startDate, DateTime endDate);
        decimal GetMonthlyRevenue(int year, int month);
        decimal GetTotalRevenue();
        Payment? GetById(int id);
        void Add(Payment payment);
        void Update(Payment payment);
        void Delete(int id);
        void RecordPaymentAndRenew(int memberId, decimal amount, string paymentMethod, int? newPlanId = null);
    }
}
