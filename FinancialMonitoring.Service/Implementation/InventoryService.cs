using FinancialMonitoring.Core.Models;
using FinancialMonitoring.Data.DB;
using FinancialMonitoring.Service.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FinancialMonitoring.Service.Implementation
{
    public class InventoryService : IInventoryService
    {
        private readonly AppDbContext _context;
        private readonly IAuditLogService _auditLog;

        public InventoryService(AppDbContext context, IAuditLogService auditLog)
        {
            _context = context;
            _auditLog = auditLog;
        }

        public async Task<IEnumerable<InventoryUsage>> GetAllByProjectIdAsync(int projectId)
        {
            return await _context.InventoryUsages
                .Where(i => i.ProjectId == projectId)
                .Include(i => i.CreatedByUser)
                .OrderByDescending(i => i.UsageDate)
                .ToListAsync();
        }

        public async Task<InventoryUsage?> GetByIdAsync(int id)
        {
            return await _context.InventoryUsages
                .Include(i => i.CreatedByUser)
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<InventoryUsage> CreateAsync(InventoryUsage usage, int createdByUserId)
        {
            usage.CreatedByUserId = createdByUserId;
            usage.CreatedAt = DateTime.UtcNow;
            usage.TotalCost = usage.QuantityUsed * usage.InternalUnitCost;

            _context.InventoryUsages.Add(usage);
            await _context.SaveChangesAsync();

            await _auditLog.LogAsync(createdByUserId, usage.ProjectId, nameof(InventoryUsage), usage.Id, AuditActions.Create);

            return usage;
        }

        public async Task<InventoryUsage> UpdateAsync(InventoryUsage usage, int modifiedByUserId)
        {
            var existing = await _context.InventoryUsages.FindAsync(usage.Id);
            if (existing == null) throw new KeyNotFoundException("Inventory usage not found");

            existing.ItemName = usage.ItemName;
            existing.QuantityUsed = usage.QuantityUsed;
            existing.InternalUnitCost = usage.InternalUnitCost;
            existing.TotalCost = usage.QuantityUsed * usage.InternalUnitCost;
            existing.UsageDate = usage.UsageDate;
            existing.ModifiedByUserId = modifiedByUserId;
            existing.ModifiedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            await _auditLog.LogAsync(modifiedByUserId, usage.ProjectId, nameof(InventoryUsage), usage.Id, AuditActions.Update);

            return existing;
        }

        public async Task DeleteAsync(int id)
        {
            var usage = await _context.InventoryUsages.FindAsync(id);
            if (usage == null) throw new KeyNotFoundException("Inventory usage not found");

            _context.InventoryUsages.Remove(usage);
            await _context.SaveChangesAsync();
        }

        public async Task<decimal> GetTotalCostAsync(int projectId)
        {
            return await _context.InventoryUsages
                .Where(i => i.ProjectId == projectId)
                .SumAsync(i => i.TotalCost);
        }

        public async Task<IEnumerable<InventoryUsage>> GetByDateRangeAsync(int projectId, DateTime startDate, DateTime endDate)
        {
            return await _context.InventoryUsages
                .Where(i => i.ProjectId == projectId && i.UsageDate >= startDate && i.UsageDate <= endDate)
                .ToListAsync();
        }
    }
}
