using FinancialMonitoring.Core.Models;
using FinancialMonitoring.Data.DB;
using FinancialMonitoring.Service.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FinancialMonitoring.Service.Implementation
{
    public class MonthlyReportService : IMonthlyReportService
    {
        private readonly AppDbContext _context;
        private readonly IAuditLogService _auditLog;
        private readonly IDevelopmentHourService _devHours;
        private readonly IExternalServiceService _externalService;
        private readonly IPrototypingService _prototyping;
        private readonly IInventoryService _inventory;
        private readonly IMilestoneService _milestone;

        public MonthlyReportService(
            AppDbContext context,
            IAuditLogService auditLog,
            IDevelopmentHourService devHours,
            IExternalServiceService externalService,
            IPrototypingService prototyping,
            IInventoryService inventory,
            IMilestoneService milestone)
        {
            _context = context;
            _auditLog = auditLog;
            _devHours = devHours;
            _externalService = externalService;
            _prototyping = prototyping;
            _inventory = inventory;
            _milestone = milestone;
        }

        public async Task<IEnumerable<MonthlyReport>> GetAllByProjectIdAsync(int projectId)
        {
            return await _context.MonthlyReports
                .Where(r => r.ProjectId == projectId)
                .OrderByDescending(r => r.Year)
                .ThenByDescending(r => r.Month)
                .ToListAsync();
        }

        public async Task<MonthlyReport?> GetByIdAsync(int id)
        {
            return await _context.MonthlyReports.FindAsync(id);
        }

        public async Task<MonthlyReport?> GetByMonthAsync(int projectId, int year, int month)
        {
            return await _context.MonthlyReports
                .FirstOrDefaultAsync(r => r.ProjectId == projectId && r.Year == year && r.Month == month);
        }

        public async Task<MonthlyReport> CreateAsync(MonthlyReport report, int createdByUserId)
        {
            report.CreatedByUserId = createdByUserId;
            report.CreatedAt = DateTime.UtcNow;

            _context.MonthlyReports.Add(report);
            await _context.SaveChangesAsync();

            await _auditLog.LogAsync(createdByUserId, report.ProjectId, nameof(MonthlyReport), report.Id, AuditActions.Create);

            return report;
        }

        public async Task<MonthlyReport> UpdateAsync(MonthlyReport report, int modifiedByUserId)
        {
            var existing = await _context.MonthlyReports.FindAsync(report.Id);
            if (existing == null) throw new KeyNotFoundException("Monthly report not found");

            existing.MoneyIn = report.MoneyIn;
            existing.MoneyOut = report.MoneyOut;
            existing.TotalCostToDate = report.TotalCostToDate;
            existing.ActualHours = report.ActualHours;
            existing.PlannedHours = report.PlannedHours;
            existing.BudgetRemaining = report.BudgetRemaining;
            existing.BudgetSpentPercentage = report.BudgetSpentPercentage;
            existing.HoursPercentage = report.HoursPercentage;
            existing.MilestonesCompletedPercentage = report.MilestonesCompletedPercentage;
            existing.OverallProgressPercentage = report.OverallProgressPercentage;
            existing.Notes = report.Notes;
            existing.Comments = report.Comments;
            existing.IsArchived = report.IsArchived;
            existing.ModifiedByUserId = modifiedByUserId;
            existing.ModifiedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            await _auditLog.LogAsync(modifiedByUserId, report.ProjectId, nameof(MonthlyReport), report.Id, AuditActions.Update);

            return existing;
        }

        public async Task DeleteAsync(int id)
        {
            var report = await _context.MonthlyReports.FindAsync(id);
            if (report == null) throw new KeyNotFoundException("Monthly report not found");

            _context.MonthlyReports.Remove(report);
            await _context.SaveChangesAsync();
        }

        public async Task<MonthlyReport> GenerateReportAsync(int projectId, int year, int month, int userId)
        {
            var project = await _context.Projects.FindAsync(projectId);
            if (project == null) throw new KeyNotFoundException("Project not found");

            var startDate = new DateTime(year, month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);

            var devHoursCost = await _devHours.GetTotalCostAsync(projectId);
            var externalCost = await _externalService.GetTotalActualCostAsync(projectId);
            var prototypingCost = await _prototyping.GetTotalCostAsync(projectId);
            var inventoryCost = await _inventory.GetTotalCostAsync(projectId);
            var usedHours = await _devHours.GetTotalUsedHoursAsync(projectId);
            var plannedHours = await _devHours.GetTotalPlannedHoursAsync(projectId);
            var completionPercentage = await _milestone.GetCompletionPercentageAsync(projectId);

            var totalCost = devHoursCost + externalCost + prototypingCost + inventoryCost;
            var budgetSpentPercent = project.TotalBudget > 0 ? (totalCost / project.TotalBudget * 100) : 0;
            var hoursUsedPercent = plannedHours > 0 ? (usedHours / plannedHours * 100) : 0;
            var overallProgress = (budgetSpentPercent + hoursUsedPercent + completionPercentage) / 3;

            var report = new MonthlyReport
            {
                ProjectId = projectId,
                Year = year,
                Month = month,
                MoneyIn = 0,
                MoneyOut = totalCost,
                TotalCostToDate = totalCost,
                ActualHours = usedHours,
                PlannedHours = plannedHours,
                BudgetRemaining = project.TotalBudget - totalCost,
                BudgetSpentPercentage = budgetSpentPercent,
                HoursPercentage = hoursUsedPercent,
                MilestonesCompletedPercentage = completionPercentage,
                OverallProgressPercentage = overallProgress,
                IsArchived = false,
                CreatedByUserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            _context.MonthlyReports.Add(report);
            await _context.SaveChangesAsync();

            await _auditLog.LogAsync(userId, projectId, nameof(MonthlyReport), report.Id, AuditActions.Create);

            return report;
        }

        public async Task<byte[]> ExportToPdfAsync(int reportId)
        {
            throw new NotImplementedException("PDF export requires integration of a PDF library like QuestPDF or iTextSharp");
        }

        public async Task<bool> ArchiveReportAsync(int reportId)
        {
            var report = await _context.MonthlyReports.FindAsync(reportId);
            if (report == null) return false;

            report.IsArchived = true;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<MonthlyReport>> GetArchivedReportsAsync(int projectId)
        {
            return await _context.MonthlyReports
                .Where(r => r.ProjectId == projectId && r.IsArchived)
                .OrderByDescending(r => r.Year)
                .ThenByDescending(r => r.Month)
                .ToListAsync();
        }
    }
}
