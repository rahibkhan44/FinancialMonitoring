using FinancialMonitoring.Core.Models;
using FinancialMonitoring.Data.DB;
using FinancialMonitoring.Service.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FinancialMonitoring.Service.Implementation
{
    public class AuditLogService : IAuditLogService
    {
        private readonly AppDbContext _context;

        public AuditLogService(AppDbContext context)
        {
            _context = context;
        }

        public async Task LogAsync(int userId, int? projectId, string entityName, int entityId, string action, string? oldValues = null, string? newValues = null, string? ipAddress = null)
        {
            var log = new AuditLog
            {
                UserId = userId,
                ProjectId = projectId,
                EntityName = entityName,
                EntityId = entityId,
                Action = action,
                OldValues = oldValues,
                NewValues = newValues,
                IpAddress = ipAddress,
                Timestamp = DateTime.UtcNow
            };

            _context.AuditLogs.Add(log);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<AuditLog>> GetByProjectIdAsync(int projectId)
        {
            return await _context.AuditLogs
                .Where(l => l.ProjectId == projectId)
                .Include(l => l.User)
                .OrderByDescending(l => l.Timestamp)
                .ToListAsync();
        }

        public async Task<IEnumerable<AuditLog>> GetByUserIdAsync(int userId)
        {
            return await _context.AuditLogs
                .Where(l => l.UserId == userId)
                .Include(l => l.User)
                .Include(l => l.Project)
                .OrderByDescending(l => l.Timestamp)
                .ToListAsync();
        }

        public async Task<IEnumerable<AuditLog>> GetByEntityAsync(string entityName, int entityId)
        {
            return await _context.AuditLogs
                .Where(l => l.EntityName == entityName && l.EntityId == entityId)
                .Include(l => l.User)
                .OrderByDescending(l => l.Timestamp)
                .ToListAsync();
        }

        public async Task<IEnumerable<AuditLog>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.AuditLogs
                .Where(l => l.Timestamp >= startDate && l.Timestamp <= endDate)
                .Include(l => l.User)
                .Include(l => l.Project)
                .OrderByDescending(l => l.Timestamp)
                .ToListAsync();
        }
    }
}