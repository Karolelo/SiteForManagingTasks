using SiteForManagingTasks.DTOs.Api;
using SiteForManagingTasks.Models.Tasks;
using SiteForManagingTasks.Models.Users;

namespace SiteForManagingTasks.Validator;

public interface IAssignmentValidator
{
    AssignTasksResult Validate(
        AppUser user,
        List<AppTask> currentTasks,
        List<AppTask> tasksToAssigned
    );
}