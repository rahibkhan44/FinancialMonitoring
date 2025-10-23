using FinancialMonitoring.Core.Models;

namespace FinancialMonitoring.Service.Interfaces
{
    public interface IInventoryService
    {
        Task<IEnumerable<InventoryUsage>> GetAllByProjectIdAsync(int projectId);
        Task<InventoryUsage?> GetByIdAsync(int id);
        Task<InventoryUsage> CreateAsync(InventoryUsage usage, int createdByUserId);
        Task<InventoryUsage> UpdateAsync(InventoryUsage usage, int modifiedByUserId);
        Task DeleteAsync(int id);
        Task<decimal> GetTotalCostAsync(int projectId);
        Task<IEnumerable<InventoryUsage>> GetByDateRangeAsync(int projectId, DateTime startDate, DateTime endDate);
    }
}