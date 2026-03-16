using SiteForManagingTasks.Data;
using SiteForManagingTasks.DTOs.Api;
using SiteForManagingTasks.DTOs.Tasks;
using SiteForManagingTasks.Models.Enums;
using SiteForManagingTasks.Models.Tasks;
using SiteForManagingTasks.Services.Interfaces;

namespace SiteForManagingTasks.Services.Implementations;

public class TaskService(MockDataStore dataStore) : ITaskService
{
    private const int PageSize = 10;
    
    public IEnumerable<TaskDto> GetUserTasks(int userId, int page)
    {
        var taskList = dataStore.Tasks.ToList();
        
        return taskList.Skip(page * PageSize).Take(PageSize).Select()
    }

    public IEnumerable<TaskDto> GetAvailableTasksForUser(int userId, int page)
    {
        throw new NotImplementedException();
    }

    public AssignTasksResult AssignTasks(int userId, List<int> taskIds)
    {
        throw new NotImplementedException();
    }

    private bool ValidateIfPageIsCorrect(List<AppTask> tasks, int page)
    {
        int pageCount = page * 10;

        return (tasks.Count - pageCount) > -10;
    }

    private TaskDto MapAppTaskToDto(AppTask task)
    {
        return task.Type switch
        {
            TaskType.Deployment => MapDeployment((DeploymentTask)task),
            TaskType.Implementation => MapImplementation((ImplementationTask)task),
            TaskType.Maintenance => MapMaintenance((MaintenanceTask)task)
        };
    }

    private DeploymentTaskDto MapDeployment(DeploymentTask task)
    {
        return new DeploymentTaskDto
        {
            Id         = task.Id,
            Title      = task.Title,
            Difficulty = task.Difficulty,
            Type       = task.Type,
            IsAssigned = task.IsAssigned,
            Deadline   = DateOnly.FromDateTime(task.Deadline),
            Scope      = task.Scope,
            Status     = task.Status
        };
    }

    private ImplementationTaskDto MapImplementation(ImplementationTask task)
    {
        return new ImplementationTaskDto
        {
            Id         = task.Id,
            Title      = task.Title,
            Difficulty = task.Difficulty,
            Type       = task.Type,
            IsAssigned = task.IsAssigned,
            Content    = task.Content,
            Status     = task.Status
        };
    }

    private MaintenanceTaskDto MapMaintenance(MaintenanceTask task)
    {
        return new MaintenanceTaskDto
        {
            Id         = task.Id,
            Title      = task.Title,
            Difficulty = task.Difficulty,
            Type       = task.Type,
            IsAssigned = task.IsAssigned,
            Deadline   = DateOnly.FromDateTime(task.Deadline),
            Services   = task.Services,
            Servers    = task.Servers,
            Status     = task.Status
        };
    }
}