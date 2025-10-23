using FinancialMonitoring.Core.Models;

namespace FinancialMonitoring.Service.Interfaces
{
    public interface IExternalServiceService
    {
        Task<IEnumerable<ExternalService>> GetAllByProjectIdAsync(int projectId);
        Task<ExternalService?> GetByIdAsync(int id);
        Task<ExternalService> CreateAsync(ExternalService service, int createdByUserId);
        Task<ExternalService> UpdateAsync(ExternalService service, int modifiedByUserId);
        Task DeleteAsync(int id);
        Task<decimal> GetTotalEstimatedCostAsync(int projectId);
        Task<decimal> GetTotalActualCostAsync(int projectId);
        Task<IEnumerable<ExternalService>> GetByServiceTypeAsync(int projectId, string serviceType);
        Task<IEnumerable<ExternalService>> GetByStatusAsync(int projectId, ExternalServiceStatus status);
    }
}