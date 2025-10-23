namespace FinancialMonitoring.Core.Models
{
    public class InventoryUsage
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal InternalUnitCost { get; set; }
        public int QuantityUsed { get; set; }
        public decimal TotalCost { get; set; }
        public DateTime UsageDate { get; set; }
        public string? PartNumber { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int CreatedByUserId { get; set; }
        public DateTime? ModifiedAt { get; set; }
        public int? ModifiedByUserId { get; set; }

        public Project Project { get; set; } = null!;
        public User CreatedByUser { get; set; } = null!;
        public User? ModifiedByUser { get; set; }
    }
}
