using FinancialMonitoring.Core.Models;

namespace FinancialMonitoring.Service.Interfaces
{
    public interface IAuditLogService
    {
        Task LogAsync(int userId, int? projectId, string entityName, int entityId, string action, string? oldValues = null, string? newValues = null, string? ipAddress = null);
        Task<IEnumerable<AuditLog>> GetByProjectIdAsync(int projectId);
        Task<IEnumerable<AuditLog>> GetByUserIdAsync(int userId);
        Task<IEnumerable<AuditLog>> GetByEntityAsync(string entityName, int entityId);
        Task<IEnumerable<AuditLog>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
    }
}