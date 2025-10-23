using FinancialMonitoring.Core.Models;

namespace FinancialMonitoring.Service.Interfaces
{
    public interface IMilestoneService
    {
        Task<IEnumerable<Milestone>> GetAllByProjectIdAsync(int projectId);
        Task<Milestone?> GetByIdAsync(int id);
        Task<Milestone> CreateAsync(Milestone milestone, int createdByUserId);
        Task<Milestone> UpdateAsync(Milestone milestone, int modifiedByUserId);
        Task DeleteAsync(int id);
        Task<int> GetTotalMilestonesAsync(int projectId);
        Task<int> GetCompletedMilestonesAsync(int projectId);
        Task<decimal> GetCompletionPercentageAsync(int projectId);
        Task<IEnumerable<Milestone>> GetByStatusAsync(int projectId, MilestoneStatus status);
        Task<IEnumerable<Milestone>> GetOverdueMilestonesAsync(int projectId);
    }
}