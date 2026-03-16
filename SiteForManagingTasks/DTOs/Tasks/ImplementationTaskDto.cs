namespace SiteForManagingTasks.DTOs.Tasks;

public class ImplementationTaskDto : TaskDto
{
    public string Content { get; set; }
    public TaskStatus Status { get; set; } 
}