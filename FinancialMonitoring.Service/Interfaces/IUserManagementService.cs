using FinancialMonitoring.Core.Models;

namespace FinancialMonitoring.Service.Interfaces
{
    public interface IUserManagementService
    {
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<User?> GetUserByIdAsync(int id);
        Task<User?> GetUserByEmailAsync(string email);
        Task<User> CreateUserAsync(User user, string password, int createdByUserId);
        Task<User> UpdateUserAsync(User user, int modifiedByUserId);
        Task DeleteUserAsync(int id);
        Task<bool> ActivateUserAsync(int id);
        Task<bool> DeactivateUserAsync(int id);
        Task<bool> ChangeUserRoleAsync(int userId, UserRole newRole, int modifiedByUserId);
        Task<bool> ResetPasswordAsync(int userId, string newPassword);
    }
}