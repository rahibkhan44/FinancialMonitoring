namespace FinancialMonitoring.Core.Models
{
    public class Project
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal TotalBudget { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public ProjectStatus Status { get; set; } = ProjectStatus.Planning;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int CreatedByUserId { get; set; }

        public ICollection<ProjectUser> ProjectUsers { get; set; } = new List<ProjectUser>();
        public ICollection<DevelopmentHourEntry> DevelopmentHours { get; set; } = new List<DevelopmentHourEntry>();
        public ICollection<ExternalService> ExternalServices { get; set; } = new List<ExternalService>();
        public ICollection<PrototypingCost> PrototypingCosts { get; set; } = new List<PrototypingCost>();
        public ICollection<InventoryUsage> InventoryUsages { get; set; } = new List<InventoryUsage>();
        public ICollection<Milestone> Milestones { get; set; } = new List<Milestone>();
        public ICollection<MonthlyReport> MonthlyReports { get; set; } = new List<MonthlyReport>();
    }

    public enum ProjectStatus
    {
        Planning = 0,
        Active = 1,
        OnHold = 2,
        Completed = 3,
        Cancelled = 4
    }
}
