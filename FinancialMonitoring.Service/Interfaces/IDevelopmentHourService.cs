using FinancialMonitoring.Core.Models;

namespace FinancialMonitoring.Service.Interfaces
{
    public interface IDevelopmentHourService
    {
        Task<IEnumerable<DevelopmentHourEntry>> GetAllByProjectIdAsync(int projectId);
        Task<DevelopmentHourEntry?> GetByIdAsync(int id);
        Task<DevelopmentHourEntry> CreateAsync(DevelopmentHourEntry entry, int createdByUserId);
        Task<DevelopmentHourEntry> UpdateAsync(DevelopmentHourEntry entry, int modifiedByUserId);
        Task DeleteAsync(int id);
        Task<decimal> GetTotalUsedHoursAsync(int projectId);
        Task<decimal> GetTotalPlannedHoursAsync(int projectId);
        Task<decimal> GetTotalCostAsync(int projectId);
        Task<IEnumerable<DevelopmentHourEntry>> GetByMonthAsync(int projectId, int year, int month);
    }
}