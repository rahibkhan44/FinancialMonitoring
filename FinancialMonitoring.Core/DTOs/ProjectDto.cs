using FinancialMonitoring.Core.Models;

namespace FinancialMonitoring.Core.DTOs
{
    public class ProjectDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal TotalBudget { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public ProjectStatus Status { get; set; }
        public int UserCount { get; set; }
        public bool IsAssigned { get; set; }

        public static ProjectDto FromProject(Project project, int? userId = null)
        {
            return new ProjectDto
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                TotalBudget = project.TotalBudget,
                StartDate = project.StartDate,
                EndDate = project.EndDate,
                Status = project.Status,
                UserCount = project.ProjectUsers?.Count ?? 0,
                IsAssigned = userId.HasValue && (project.ProjectUsers?.Any(pu => pu.UserId == userId.Value) ?? false)
            };
        }
    }
}
