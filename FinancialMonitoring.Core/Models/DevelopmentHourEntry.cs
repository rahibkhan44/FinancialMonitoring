namespace FinancialMonitoring.Core.Models
{
    public class DevelopmentHourEntry
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public string Department { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal PlannedHours { get; set; }
        public decimal UsedHours { get; set; }
        public decimal HourlyRate { get; set; } = 90m;
        public DateTime Month { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int CreatedByUserId { get; set; }
        public DateTime? ModifiedAt { get; set; }
        public int? ModifiedByUserId { get; set; }

        public Project Project { get; set; } = null!;
        public User CreatedByUser { get; set; } = null!;
        public User? ModifiedByUser { get; set; }
    }
}
