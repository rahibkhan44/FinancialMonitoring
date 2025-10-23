namespace FinancialMonitoring.Core.Models
{
    public class ExternalService
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public string VendorName { get; set; } = string.Empty;
        public string ServiceType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal EstimatedCost { get; set; }
        public decimal ActualCost { get; set; }
        public string? InvoiceReference { get; set; }
        public DateTime ServiceDate { get; set; }
        public ExternalServiceStatus Status { get; set; } = ExternalServiceStatus.Planned;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int CreatedByUserId { get; set; }
        public DateTime? ModifiedAt { get; set; }
        public int? ModifiedByUserId { get; set; }

        public Project Project { get; set; } = null!;
        public User CreatedByUser { get; set; } = null!;
        public User? ModifiedByUser { get; set; }
    }

    public enum ExternalServiceStatus
    {
        Planned = 0,
        InProgress = 1,
        Completed = 2,
        Invoiced = 3,
        Paid = 4
    }

    public static class ExternalServiceTypes
    {
        public const string InjectionMolding = "Injection molding";
        public const string ClinicalEvaluation = "Clinical & Biological evaluation";
        public const string IECTesting = "IEC testing";
        public const string CleaningValidation = "Cleaning validation";
    }
}
