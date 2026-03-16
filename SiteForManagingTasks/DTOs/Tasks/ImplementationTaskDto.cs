namespace SiteForManagingTasks.DTOs.Tasks;
using TaskStatus = Models.Enums.TaskStatus;
public class ImplementationTaskDto : TaskDto
{
    public string Content { get; set; }
    public TaskStatus Status { get; set; } 
}