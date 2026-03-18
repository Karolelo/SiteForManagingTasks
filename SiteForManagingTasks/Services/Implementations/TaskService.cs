using SiteForManagingTasks.Data;
using SiteForManagingTasks.DTOs.Api;
using SiteForManagingTasks.DTOs.Tasks;
using SiteForManagingTasks.Models.Enums;
using SiteForManagingTasks.Models.Tasks;
using SiteForManagingTasks.Services.Interfaces;
using SiteForManagingTasks.Validator;

namespace SiteForManagingTasks.Services.Implementations;

public class TaskService(MockDataStore dataStore,IAssignmentValidator validator) : ITaskService
{
    private const int PageSize = 10;
    
    public PagedResult<TaskDto> GetUserTasks(int userId, int page)
    {
        if (!IsUserExists(userId))
            throw new ArgumentException($"User with Id: {userId} not exist");

        var taskList = dataStore.Tasks
            .Where(t => t.AssignedUserId == userId)
            .OrderByDescending(t => t.Difficulty)
            .Select(MapAppTaskToDto);
        
        return PagedResult<TaskDto>.Create(taskList,page,PageSize);
    }

    public PagedResult<TaskDto> GetAvailableTasksForUser(int userId, int page)
    {
        var user = dataStore.Users.FirstOrDefault(u => u.Id == userId);
        if (user is null)
            throw new ArgumentException($"User with Id: {userId} not exist");
        
        var taskList = dataStore.Tasks
            .Where(t => !t.IsAssigned && IsTaskAllowedForUser(t, user.Type))
            .OrderByDescending(t => t.Difficulty)   
            .Select(MapAppTaskToDto);
        
        return PagedResult<TaskDto>.Create(taskList,page,PageSize);
    }
    
    public AssignTasksResult AssignTasks(int userId, List<int> tasksIds)
    {
        var user = dataStore.Users.FirstOrDefault(u => u.Id == userId);
        if (user is null)
            return AssignTasksResult.Fail($"User with Id: {userId} not exist");

        var tasksToAssign = MapIdsToTasks(tasksIds);
        
        var currentTasks = dataStore.Tasks
            .Where(t => t.AssignedUserId == userId)
            .ToList();
        
        var result = validator.Validate(user, currentTasks, tasksToAssign);
        if (!result.Success)
            return result;

        foreach (var taskId in tasksIds)
            dataStore.AssignedUserToTask(userId, taskId);

        return AssignTasksResult.Ok();
    }
    
    //Nie jestem pewien co do tej metody
    //Ale ostatecznie i tak musze to gdzies zwalidoać 
    private List<AppTask> MapIdsToTasks(List<int> tasksIds)
    {
        var tasksList = dataStore.Tasks
            .Where(t => tasksIds.Contains(t.Id))
            .ToList();

        if (tasksList.Count != tasksIds.Count)
        {
            var foundIds = tasksList.Select(t => t.Id).ToHashSet();
            var missingIds = tasksIds.Where(id => !foundIds.Contains(id)).ToList();
            throw new ArgumentException($"Some ids not found: {string.Join(", ", missingIds)}");
        }

        return tasksList;
    }
    private TaskDto MapAppTaskToDto(AppTask task)
    {
        return task.Type switch
        {
            TaskType.Deployment => MapDeployment((DeploymentTask)task),
            TaskType.Implementation => MapImplementation((ImplementationTask)task),
            TaskType.Maintenance => MapMaintenance((MaintenanceTask)task),
            _ => throw new ArgumentException("Such task type is not yet implemented")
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
            Status     = task.Status.ToString()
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
            Status     = task.Status.ToString()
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
            Status     = task.Status.ToString()
        };
    }
    
    private bool IsTaskAllowedForUser(AppTask task, UserType userType) =>
        userType switch
        {
            UserType.Developer => task.Type == TaskType.Implementation,
            UserType.DevOps    => true,
            _                  => false
        };

    private bool IsUserExists(int userId) =>
        dataStore.Users.Any(u => u.Id == userId);
}