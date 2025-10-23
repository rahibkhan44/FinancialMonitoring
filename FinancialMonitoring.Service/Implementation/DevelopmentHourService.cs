using FinancialMonitoring.Core.Models;
using FinancialMonitoring.Data.DB;
using FinancialMonitoring.Service.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FinancialMonitoring.Service.Implementation
{
    public class DevelopmentHourService : IDevelopmentHourService
    {
        private readonly AppDbContext _context;
        private readonly IAuditLogService _auditLog;

        public DevelopmentHourService(AppDbContext context, IAuditLogService auditLog)
        {
            _context = context;
            _auditLog = auditLog;
        }

        public async Task<IEnumerable<DevelopmentHourEntry>> GetAllByProjectIdAsync(int projectId)
        {
            return await _context.DevelopmentHourEntries
                .Where(e => e.ProjectId == projectId)
                .Include(e => e.CreatedByUser)
                .OrderByDescending(e => e.Month)
                .ToListAsync();
        }

        public async Task<DevelopmentHourEntry?> GetByIdAsync(int id)
        {
            return await _context.DevelopmentHourEntries
                .Include(e => e.CreatedByUser)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<DevelopmentHourEntry> CreateAsync(DevelopmentHourEntry entry, int createdByUserId)
        {
            entry.CreatedByUserId = createdByUserId;
            entry.CreatedAt = DateTime.UtcNow;

            _context.DevelopmentHourEntries.Add(entry);
            await _context.SaveChangesAsync();

            await _auditLog.LogAsync(createdByUserId, entry.ProjectId, nameof(DevelopmentHourEntry), entry.Id, AuditActions.Create);

            return entry;
        }

        public async Task<DevelopmentHourEntry> UpdateAsync(DevelopmentHourEntry entry, int modifiedByUserId)
        {
            var existing = await _context.DevelopmentHourEntries.FindAsync(entry.Id);
            if (existing == null) throw new KeyNotFoundException("Development hour entry not found");

            existing.Department = entry.Department;
            existing.Category = entry.Category;
            existing.PlannedHours = entry.PlannedHours;
            existing.UsedHours = entry.UsedHours;
            existing.HourlyRate = entry.HourlyRate;
            existing.Month = entry.Month;
            existing.ModifiedByUserId = modifiedByUserId;
            existing.ModifiedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            await _auditLog.LogAsync(modifiedByUserId, entry.ProjectId, nameof(DevelopmentHourEntry), entry.Id, AuditActions.Update);

            return existing;
        }

        public async Task DeleteAsync(int id)
        {
            var entry = await _context.DevelopmentHourEntries.FindAsync(id);
            if (entry == null) throw new KeyNotFoundException("Development hour entry not found");

            _context.DevelopmentHourEntries.Remove(entry);
            await _context.SaveChangesAsync();
        }

        public async Task<decimal> GetTotalUsedHoursAsync(int projectId)
        {
            return await _context.DevelopmentHourEntries
                .Where(e => e.ProjectId == projectId)
                .SumAsync(e => e.UsedHours);
        }

        public async Task<decimal> GetTotalPlannedHoursAsync(int projectId)
        {
            return await _context.DevelopmentHourEntries
                .Where(e => e.ProjectId == projectId)
                .SumAsync(e => e.PlannedHours);
        }

        public async Task<decimal> GetTotalCostAsync(int projectId)
        {
            return await _context.DevelopmentHourEntries
                .Where(e => e.ProjectId == projectId)
                .SumAsync(e => e.UsedHours * e.HourlyRate);
        }

        public async Task<IEnumerable<DevelopmentHourEntry>> GetByMonthAsync(int projectId, int year, int month)
        {
            var startDate = new DateTime(year, month, 1);
            var endDate = startDate.AddMonths(1);

            return await _context.DevelopmentHourEntries
                .Where(e => e.ProjectId == projectId && e.Month >= startDate && e.Month < endDate)
                .Include(e => e.CreatedByUser)
                .ToListAsync();
        }
    }
}