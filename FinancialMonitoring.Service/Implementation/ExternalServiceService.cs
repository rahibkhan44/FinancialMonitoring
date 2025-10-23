using FinancialMonitoring.Core.Models;
using FinancialMonitoring.Data.DB;
using FinancialMonitoring.Service.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FinancialMonitoring.Service.Implementation
{
    public class ExternalServiceService : IExternalServiceService
    {
        private readonly AppDbContext _context;
        private readonly IAuditLogService _auditLog;

        public ExternalServiceService(AppDbContext context, IAuditLogService auditLog)
        {
            _context = context;
            _auditLog = auditLog;
        }

        public async Task<IEnumerable<ExternalService>> GetAllByProjectIdAsync(int projectId)
        {
            return await _context.ExternalServices
                .Where(s => s.ProjectId == projectId)
                .Include(s => s.CreatedByUser)
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();
        }

        public async Task<ExternalService?> GetByIdAsync(int id)
        {
            return await _context.ExternalServices
                .Include(s => s.CreatedByUser)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<ExternalService> CreateAsync(ExternalService service, int createdByUserId)
        {
            service.CreatedByUserId = createdByUserId;
            service.CreatedAt = DateTime.UtcNow;

            _context.ExternalServices.Add(service);
            await _context.SaveChangesAsync();

            await _auditLog.LogAsync(createdByUserId, service.ProjectId, nameof(ExternalService), service.Id, AuditActions.Create);

            return service;
        }

        public async Task<ExternalService> UpdateAsync(ExternalService service, int modifiedByUserId)
        {
            var existing = await _context.ExternalServices.FindAsync(service.Id);
            if (existing == null) throw new KeyNotFoundException("External service not found");

            existing.VendorName = service.VendorName;
            existing.ServiceType = service.ServiceType;
            existing.EstimatedCost = service.EstimatedCost;
            existing.ActualCost = service.ActualCost;
            existing.InvoiceReference = service.InvoiceReference;
            existing.Status = service.Status;
            existing.ModifiedByUserId = modifiedByUserId;
            existing.ModifiedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            await _auditLog.LogAsync(modifiedByUserId, service.ProjectId, nameof(ExternalService), service.Id, AuditActions.Update);

            return existing;
        }

        public async Task DeleteAsync(int id)
        {
            var service = await _context.ExternalServices.FindAsync(id);
            if (service == null) throw new KeyNotFoundException("External service not found");

            _context.ExternalServices.Remove(service);
            await _context.SaveChangesAsync();
        }

        public async Task<decimal> GetTotalEstimatedCostAsync(int projectId)
        {
            return await _context.ExternalServices
                .Where(s => s.ProjectId == projectId)
                .SumAsync(s => s.EstimatedCost);
        }

        public async Task<decimal> GetTotalActualCostAsync(int projectId)
        {
            return await _context.ExternalServices
                .Where(s => s.ProjectId == projectId)
                .SumAsync(s => s.ActualCost);
        }

        public async Task<IEnumerable<ExternalService>> GetByServiceTypeAsync(int projectId, string serviceType)
        {
            return await _context.ExternalServices
                .Where(s => s.ProjectId == projectId && s.ServiceType == serviceType)
                .ToListAsync();
        }

        public async Task<IEnumerable<ExternalService>> GetByStatusAsync(int projectId, ExternalServiceStatus status)
        {
            return await _context.ExternalServices
                .Where(s => s.ProjectId == projectId && s.Status == status)
                .ToListAsync();
        }
    }
}
