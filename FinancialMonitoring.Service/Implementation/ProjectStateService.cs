using FinancialMonitoring.Core.DTOs;
using FinancialMonitoring.Core.Models;

namespace FinancialMonitoring.Service.Implementation
{
    public class ProjectStateService
    {
        private ProjectDto? _currentProject;

        public event Action? ProjectChanged;

        public ProjectDto? CurrentProject => _currentProject;
        public bool HasSelectedProject => _currentProject != null;

        public void SetCurrentProject(ProjectDto project)
        {
            _currentProject = project;
            ProjectChanged?.Invoke();
        }

        public void SetCurrentProject(Project project, int? userId = null)
        {
            _currentProject = ProjectDto.FromProject(project, userId);
            ProjectChanged?.Invoke();
        }

        public void ClearCurrentProject()
        {
            _currentProject = null;
            ProjectChanged?.Invoke();
        }

        public int? GetCurrentProjectId()
        {
            return _currentProject?.Id;
        }
    }
}
