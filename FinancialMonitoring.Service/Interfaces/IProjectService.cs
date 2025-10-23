using FinancialMonitoring.Core.Models;

namespace FinancialMonitoring.Service.Interfaces
{
    public interface IProjectService
    {
        Task<IEnumerable<Project>> GetAllProjectsAsync();
        Task<Project?> GetProjectByIdAsync(int id);
        Task<IEnumerable<Project>> GetProjectsByUserIdAsync(int userId);
        Task<Project> CreateProjectAsync(Project project, int createdByUserId);
        Task<Project> UpdateProjectAsync(Project project, int modifiedByUserId);
        Task DeleteProjectAsync(int id);
        Task<bool> AssignUserToProjectAsync(int projectId, int userId, int assignedByUserId);
        Task<bool> RemoveUserFromProjectAsync(int projectId, int userId);
        Task<IEnumerable<User>> GetProjectUsersAsync(int projectId);
    }
}