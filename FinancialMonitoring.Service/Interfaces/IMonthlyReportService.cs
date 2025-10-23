using FinancialMonitoring.Core.Models;

namespace FinancialMonitoring.Service.Interfaces
{
    public interface IMonthlyReportService
    {
        Task<IEnumerable<MonthlyReport>> GetAllByProjectIdAsync(int projectId);
        Task<MonthlyReport?> GetByIdAsync(int id);
        Task<MonthlyReport?> GetByMonthAsync(int projectId, int year, int month);
        Task<MonthlyReport> CreateAsync(MonthlyReport report, int createdByUserId);
        Task<MonthlyReport> UpdateAsync(MonthlyReport report, int modifiedByUserId);
        Task DeleteAsync(int id);
        Task<MonthlyReport> GenerateReportAsync(int projectId, int year, int month, int userId);
        Task<byte[]> ExportToPdfAsync(int reportId);
        Task<bool> ArchiveReportAsync(int reportId);
        Task<IEnumerable<MonthlyReport>> GetArchivedReportsAsync(int projectId);
    }
}