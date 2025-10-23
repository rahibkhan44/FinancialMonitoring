using FinancialMonitoring.Core.Models;
using FinancialMonitoring.Data.DB;
using FinancialMonitoring.Service.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FinancialMonitoring.Service.Implementation
{
    public class MilestoneService : IMilestoneService
    {
        private readonly AppDbContext _context;
        private readonly IAuditLogService _auditLog;

        public MilestoneService(AppDbContext context, IAuditLogService auditLog)
        {
            _context = context;
            _auditLog = auditLog;
        }

        public async Task<IEnumerable<Milestone>> GetAllByProjectIdAsync(int projectId)
        {
            return await _context.Milestones
                .Where(m => m.ProjectId == projectId)
                .Include(m => m.CreatedByUser)
                .OrderBy(m => m.DueDate)
                .ToListAsync();
        }

        public async Task<Milestone?> GetByIdAsync(int id)
        {
            return await _context.Milestones
                .Include(m => m.CreatedByUser)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<Milestone> CreateAsync(Milestone milestone, int createdByUserId)
        {
            milestone.CreatedByUserId = createdByUserId;
            milestone.CreatedAt = DateTime.UtcNow;

            _context.Milestones.Add(milestone);
            await _context.SaveChangesAsync();

            await _auditLog.LogAsync(createdByUserId, milestone.ProjectId, nameof(Milestone), milestone.Id, AuditActions.Create);

            return milestone;
        }

        public async Task<Milestone> UpdateAsync(Milestone milestone, int modifiedByUserId)
        {
            var existing = await _context.Milestones.FindAsync(milestone.Id);
            if (existing == null) throw new KeyNotFoundException("Milestone not found");

            existing.Title = milestone.Title;
            existing.Description = milestone.Description;
            existing.DueDate = milestone.DueDate;
            existing.ActualCompletionDate = milestone.ActualCompletionDate;
            existing.ResponsibleUserId = milestone.ResponsibleUserId;
            existing.Status = milestone.Status;
            existing.ModifiedByUserId = modifiedByUserId;
            existing.ModifiedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            await _auditLog.LogAsync(modifiedByUserId, milestone.ProjectId, nameof(Milestone), milestone.Id, AuditActions.Update);

            return existing;
        }

        public async Task DeleteAsync(int id)
        {
            var milestone = await _context.Milestones.FindAsync(id);
            if (milestone == null) throw new KeyNotFoundException("Milestone not found");

            _context.Milestones.Remove(milestone);
            await _context.SaveChangesAsync();
        }

        public async Task<int> GetTotalMilestonesAsync(int projectId)
        {
            return await _context.Milestones
                .Where(m => m.ProjectId == projectId)
                .CountAsync();
        }

        public async Task<int> GetCompletedMilestonesAsync(int projectId)
        {
            return await _context.Milestones
                .Where(m => m.ProjectId == projectId && m.Status == MilestoneStatus.Complete)
                .CountAsync();
        }

        public async Task<decimal> GetCompletionPercentageAsync(int projectId)
        {
            var total = await GetTotalMilestonesAsync(projectId);
            if (total == 0) return 0;

            var completed = await GetCompletedMilestonesAsync(projectId);
            return (decimal)completed / total * 100;
        }

        public async Task<IEnumerable<Milestone>> GetByStatusAsync(int projectId, MilestoneStatus status)
        {
            return await _context.Milestones
                .Where(m => m.ProjectId == projectId && m.Status == status)
                .ToListAsync();
        }

        public async Task<IEnumerable<Milestone>> GetOverdueMilestonesAsync(int projectId)
        {
            var now = DateTime.UtcNow;
            return await _context.Milestones
                .Where(m => m.ProjectId == projectId && m.DueDate < now && m.Status != MilestoneStatus.Complete)
                .ToListAsync();
        }
    }
}
