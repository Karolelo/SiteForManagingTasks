using SiteForManagingTasks.DTOs.Api;
using SiteForManagingTasks.DTOs.Tasks;
using SiteForManagingTasks.Models.Tasks;

namespace SiteForManagingTasks.Services.Interfaces;

public interface ITaskService
{
    IEnumerable<TaskDto> GetUserTasks(int userId, int page);
    IEnumerable<TaskDto> GetAvailableTasksForUser(int userId, int page);
    AssignTasksResult AssignTasks(int userId, List<int> taskIds);
}