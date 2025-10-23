using FinancialMonitoring.Core.Models;
using FinancialMonitoring.Data.DB;
using FinancialMonitoring.Service.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FinancialMonitoring.Service.Implementation
{
    public class UserManagementService : IUserManagementService
    {
        private readonly AppDbContext _context;
        private readonly IAuditLogService _auditLog;

        public UserManagementService(AppDbContext context, IAuditLogService auditLog)
        {
            _context = context;
            _auditLog = auditLog;
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await _context.Users
                .OrderBy(u => u.LastName)
                .ThenBy(u => u.FirstName)
                .ToListAsync();
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
        }

        public async Task<User> CreateUserAsync(User user, string password, int createdByUserId)
        {
            var existingUser = await GetUserByEmailAsync(user.Email);
            if (existingUser != null)
                throw new InvalidOperationException("User with this email already exists");

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
            user.IsActive = true;
            user.CreatedAt = DateTime.UtcNow;

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            await _auditLog.LogAsync(createdByUserId, null, nameof(User), user.Id, AuditActions.Create);

            return user;
        }

        public async Task<User> UpdateUserAsync(User user, int modifiedByUserId)
        {
            var existing = await _context.Users.FindAsync(user.Id);
            if (existing == null) throw new KeyNotFoundException("User not found");

            existing.FirstName = user.FirstName;
            existing.LastName = user.LastName;
            existing.Email = user.Email;
            existing.Role = user.Role;

            await _context.SaveChangesAsync();
            await _auditLog.LogAsync(modifiedByUserId, null, nameof(User), user.Id, AuditActions.Update);

            return existing;
        }

        public async Task DeleteUserAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) throw new KeyNotFoundException("User not found");

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ActivateUserAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return false;

            user.IsActive = true;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeactivateUserAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return false;

            user.IsActive = false;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ChangeUserRoleAsync(int userId, UserRole newRole, int modifiedByUserId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return false;

            var oldRole = user.Role;
            user.Role = newRole;

            await _context.SaveChangesAsync();
            await _auditLog.LogAsync(modifiedByUserId, null, nameof(User), userId, AuditActions.Update, 
                $"Role: {oldRole}", $"Role: {newRole}");

            return true;
        }

        public async Task<bool> ResetPasswordAsync(int userId, string newPassword)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return false;

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
