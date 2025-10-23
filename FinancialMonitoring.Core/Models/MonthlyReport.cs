namespace FinancialMonitoring.Core.Models
{
    public class MonthlyReport
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal MoneyIn { get; set; }
        public decimal MoneyOut { get; set; }
        public decimal TotalCostToDate { get; set; }
        public decimal BudgetRemaining { get; set; }
        public decimal PlannedHours { get; set; }
        public decimal ActualHours { get; set; }
        public decimal HoursPercentage { get; set; }
        public decimal BudgetSpentPercentage { get; set; }
        public decimal MilestonesCompletedPercentage { get; set; }
        public decimal OverallProgressPercentage { get; set; }
        public string? Notes { get; set; }
        public string? Comments { get; set; }
        public bool IsArchived { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int CreatedByUserId { get; set; }
        public DateTime? ModifiedAt { get; set; }
        public int? ModifiedByUserId { get; set; }

        public Project Project { get; set; } = null!;
        public User CreatedByUser { get; set; } = null!;
        public User? ModifiedByUser { get; set; }
    }
}
