using System.ComponentModel.DataAnnotations;
using SiteForManagingTasks.Models.Enums;
using TaskStatus = System.Threading.Tasks.TaskStatus;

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