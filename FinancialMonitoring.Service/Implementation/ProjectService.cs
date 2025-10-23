using FinancialMonitoring.Core.Models;
using FinancialMonitoring.Data.DB;
using FinancialMonitoring.Service.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FinancialMonitoring.Service.Implementation
{
    public class ProjectService : IProjectService
    {
        private readonly AppDbContext _context;
        private readonly IAuditLogService _auditLog;

        public ProjectService(AppDbContext context, IAuditLogService auditLog)
        {
            _context = context;
            _auditLog = auditLog;
        }

        public async Task<IEnumerable<Project>> GetAllProjectsAsync()
        {
            return await _context.Projects
                .Include(p => p.ProjectUsers)
                .ThenInclude(pu => pu.User)
                .ToListAsync();
        }

        public async Task<Project?> GetProjectByIdAsync(int id)
        {
            return await _context.Projects
                .Include(p => p.ProjectUsers)
                .ThenInclude(pu => pu.User)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Project>> GetProjectsByUserIdAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            
            if (user?.Role == UserRole.Admin)
            {
                return await _context.Projects
                    .Include(p => p.ProjectUsers)
                    .ThenInclude(pu => pu.User)
                    .ToListAsync();
            }
            
            return await _context.ProjectUsers
                .Where(pu => pu.UserId == userId)
                .Include(pu => pu.Project)
                .ThenInclude(p => p.ProjectUsers)
                .Select(pu => pu.Project)
                .ToListAsync();
        }

        public async Task<Project> CreateProjectAsync(Project project, int createdByUserId)
        {
            project.CreatedByUserId = createdByUserId;
            project.CreatedAt = DateTime.UtcNow;
            
            _context.Projects.Add(project);
            await _context.SaveChangesAsync();

            await _auditLog.LogAsync(createdByUserId, project.Id, nameof(Project), project.Id, AuditActions.Create);

            return project;
        }

        public async Task<Project> UpdateProjectAsync(Project project, int modifiedByUserId)
        {
            var existing = await _context.Projects.FindAsync(project.Id);
            if (existing == null) throw new KeyNotFoundException("Project not found");

            existing.Name = project.Name;
            existing.Description = project.Description;
            existing.TotalBudget = project.TotalBudget;
            existing.StartDate = project.StartDate;
            existing.EndDate = project.EndDate;
            existing.Status = project.Status;

            await _context.SaveChangesAsync();
            await _auditLog.LogAsync(modifiedByUserId, project.Id, nameof(Project), project.Id, AuditActions.Update);

            return existing;
        }

        public async Task DeleteProjectAsync(int id)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project == null) throw new KeyNotFoundException("Project not found");

            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> AssignUserToProjectAsync(int projectId, int userId, int assignedByUserId)
        {
            var exists = await _context.ProjectUsers
                .AnyAsync(pu => pu.ProjectId == projectId && pu.UserId == userId);

            if (exists) return false;

            var projectUser = new ProjectUser
            {
                ProjectId = projectId,
                UserId = userId,
                AssignedByUserId = assignedByUserId,
                AssignedAt = DateTime.UtcNow
            };

            _context.ProjectUsers.Add(projectUser);
            await _context.SaveChangesAsync();
            await _auditLog.LogAsync(assignedByUserId, projectId, nameof(ProjectUser), projectUser.Id, AuditActions.Create);

            return true;
        }

        public async Task<bool> RemoveUserFromProjectAsync(int projectId, int userId)
        {
            var projectUser = await _context.ProjectUsers
                .FirstOrDefaultAsync(pu => pu.ProjectId == projectId && pu.UserId == userId);

            if (projectUser == null) return false;

            _context.ProjectUsers.Remove(projectUser);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<User>> GetProjectUsersAsync(int projectId)
        {
            return await _context.ProjectUsers
                .Where(pu => pu.ProjectId == projectId)
                .Include(pu => pu.User)
                .Select(pu => pu.User)
                .ToListAsync();
        }
    }
}