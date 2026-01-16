using System.Collections.Generic;
using GymManagement.Models;

namespace GymManagement.Services
{
    /// <summary>
    /// Interface for membership plan management operations.
    /// </summary>
    public interface IMembershipPlanService
    {
        IEnumerable<MembershipPlan> GetAll();
        IEnumerable<MembershipPlan> GetActive();
        MembershipPlan? GetById(int id);
        void Add(MembershipPlan plan);
        void Update(MembershipPlan plan);
        void Delete(int id);
    }
}
