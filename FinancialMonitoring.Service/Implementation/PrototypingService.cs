using FinancialMonitoring.Core.Models;
using FinancialMonitoring.Data.DB;
using FinancialMonitoring.Service.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FinancialMonitoring.Service.Implementation
{
    public class PrototypingService : IPrototypingService
    {
        private readonly AppDbContext _context;
        private readonly IAuditLogService _auditLog;

        public PrototypingService(AppDbContext context, IAuditLogService auditLog)
        {
            _context = context;
            _auditLog = auditLog;
        }

        public async Task<IEnumerable<PrototypingCost>> GetAllByProjectIdAsync(int projectId)
        {
            return await _context.PrototypingCosts
                .Where(p => p.ProjectId == projectId)
                .Include(p => p.CreatedByUser)
                .OrderByDescending(p => p.OrderDate)
                .ToListAsync();
        }

        public async Task<PrototypingCost?> GetByIdAsync(int id)
        {
            return await _context.PrototypingCosts
                .Include(p => p.CreatedByUser)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<PrototypingCost> CreateAsync(PrototypingCost cost, int createdByUserId)
        {
            cost.CreatedByUserId = createdByUserId;
            cost.CreatedAt = DateTime.UtcNow;
            cost.TotalCost = cost.Quantity * cost.UnitCost;

            _context.PrototypingCosts.Add(cost);
            await _context.SaveChangesAsync();

            await _auditLog.LogAsync(createdByUserId, cost.ProjectId, nameof(PrototypingCost), cost.Id, AuditActions.Create);

            return cost;
        }

        public async Task<PrototypingCost> UpdateAsync(PrototypingCost cost, int modifiedByUserId)
        {
            var existing = await _context.PrototypingCosts.FindAsync(cost.Id);
            if (existing == null) throw new KeyNotFoundException("Prototyping cost not found");

            existing.ItemName = cost.ItemName;
            existing.Quantity = cost.Quantity;
            existing.UnitCost = cost.UnitCost;
            existing.TotalCost = cost.Quantity * cost.UnitCost;
            existing.OrderDate = cost.OrderDate;
            existing.ModifiedByUserId = modifiedByUserId;
            existing.ModifiedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            await _auditLog.LogAsync(modifiedByUserId, cost.ProjectId, nameof(PrototypingCost), cost.Id, AuditActions.Update);

            return existing;
        }

        public async Task DeleteAsync(int id)
        {
            var cost = await _context.PrototypingCosts.FindAsync(id);
            if (cost == null) throw new KeyNotFoundException("Prototyping cost not found");

            _context.PrototypingCosts.Remove(cost);
            await _context.SaveChangesAsync();
        }

        public async Task<decimal> GetTotalCostAsync(int projectId)
        {
            return await _context.PrototypingCosts
                .Where(p => p.ProjectId == projectId)
                .SumAsync(p => p.TotalCost);
        }

        public async Task<IEnumerable<PrototypingCost>> GetByDateRangeAsync(int projectId, DateTime startDate, DateTime endDate)
        {
            return await _context.PrototypingCosts
                .Where(p => p.ProjectId == projectId && p.OrderDate >= startDate && p.OrderDate <= endDate)
                .ToListAsync();
        }
    }
}
