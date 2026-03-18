namespace SiteForManagingTasks.DTOs.Tasks;
using TaskStatus = Models.Enums.TaskStatus;
public class ImplementationTaskDto : TaskDto
{
    public string Content { get; set; }
    public string Status { get; set; } 
}