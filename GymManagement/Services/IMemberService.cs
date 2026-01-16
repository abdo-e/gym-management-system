using System.Collections.Generic;
using GymManagement.Models;

namespace GymManagement.Services
{
    /// <summary>
    /// Interface for member management operations.
    /// </summary>
    public interface IMemberService
    {
        IEnumerable<Member> GetAll();
        IEnumerable<Member> Search(string searchText, string? statusFilter = null, int? planFilter = null, string? genderFilter = null);
        Member? GetById(int id);
        Member? GetByPhone(string phone);
        Member? GetByEmail(string email);
        IEnumerable<Member> GetExpiringMembers(int withinDays = 7);
        IEnumerable<Member> GetExpiredMembers();
        int GetActiveMemberCount();
        void Add(Member member);
        void Update(Member member);
        void Delete(int id);
    }
}
