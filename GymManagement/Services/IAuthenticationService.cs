using GymManagement.Models;

namespace GymManagement.Services
{
    /// <summary>
    /// Interface for authentication service.
    /// </summary>
    public interface IAuthenticationService
    {
        Admin? CurrentUser { get; }
        bool IsAuthenticated { get; }
        bool IsAdmin { get; }
        
        bool Login(string username, string password);
        void Logout();
    }
}
