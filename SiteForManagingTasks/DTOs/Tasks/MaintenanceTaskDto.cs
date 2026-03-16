namespace SiteForManagingTasks.DTOs.Tasks;

public class MaintenanceTaskDto : TaskDto
{
    public DateOnly Deadline { get; set; }
    public string Services { get; set; } = string.Empty;   
    public string Servers { get; set; } = string.Empty;     
    public TaskStatus Status { get; set; }
}