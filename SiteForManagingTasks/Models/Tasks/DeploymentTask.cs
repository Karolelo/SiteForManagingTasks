using System.ComponentModel.DataAnnotations;
using TaskStatus = SiteForManagingTasks.Models.Enums.TaskStatus;

namespace SiteForManagingTasks.Models.Tasks;

public class DeploymentTask : AppTask
{
    [Required]
    public DateTime Deadline { get; set; }
    
    [Required]
    [MaxLength(400)]
    public string Scope { get; set; }
    
    [Required]
    public TaskStatus Status { get; set; }
}