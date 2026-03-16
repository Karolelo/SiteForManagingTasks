namespace SiteForManagingTasks.DTOs.Tasks;
using TaskStatus = Models.Enums.TaskStatus;
public class DeploymentTaskDto : TaskDto
{
    public DateOnly Deadline { get; set; }
    public string Scope { get; set; }
    public TaskStatus Status { get; set; }  
}