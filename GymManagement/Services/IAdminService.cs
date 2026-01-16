using System.Collections.Generic;
using GymManagement.Models;

namespace GymManagement.Services
{
    /// <summary>
    /// Interface for admin management operations.
    /// </summary>
    public interface IAdminService
    {
        IEnumerable<Admin> GetAll();
        IEnumerable<Admin> GetActive();
        Admin? GetById(int id);
        Admin? GetByUsername(string username);
        void Add(Admin admin, string password);
        void Update(Admin admin);
        void UpdatePassword(int adminId, string newPassword);
        void Delete(int id);
    }
}
