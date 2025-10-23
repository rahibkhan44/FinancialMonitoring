using FinancialMonitoring.Core.Models;

namespace FinancialMonitoring.Service.Interfaces
{
    public interface IPrototypingService
    {
        Task<IEnumerable<PrototypingCost>> GetAllByProjectIdAsync(int projectId);
        Task<PrototypingCost?> GetByIdAsync(int id);
        Task<PrototypingCost> CreateAsync(PrototypingCost cost, int createdByUserId);
        Task<PrototypingCost> UpdateAsync(PrototypingCost cost, int modifiedByUserId);
        Task DeleteAsync(int id);
        Task<decimal> GetTotalCostAsync(int projectId);
        Task<IEnumerable<PrototypingCost>> GetByDateRangeAsync(int projectId, DateTime startDate, DateTime endDate);
    }
}