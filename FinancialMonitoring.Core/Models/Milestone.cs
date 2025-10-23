namespace FinancialMonitoring.Core.Models
{
    public class Milestone
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime DueDate { get; set; }
        public DateTime? ActualCompletionDate { get; set; }
        public int ResponsibleUserId { get; set; }
        public MilestoneStatus Status { get; set; } = MilestoneStatus.OnTrack;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int CreatedByUserId { get; set; }
        public DateTime? ModifiedAt { get; set; }
        public int? ModifiedByUserId { get; set; }

        public Project Project { get; set; } = null!;
        public User ResponsibleUser { get; set; } = null!;
        public User CreatedByUser { get; set; } = null!;
        public User? ModifiedByUser { get; set; }
    }

    public enum MilestoneStatus
    {
        OnTrack = 0,
        Delayed = 1,
        Complete = 2,
        Cancelled = 3
    }
}
