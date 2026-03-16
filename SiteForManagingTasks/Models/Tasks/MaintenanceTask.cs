using System.ComponentModel.DataAnnotations;
using TaskStatus = SiteForManagingTasks.Models.Enums;

namespace SiteForManagingTasks.Models.Tasks;

public class MaintenanceTask : AppTask
{
    [Required]
    public DateTime Deadline { get; set; }
    
    [Required]
    [MaxLength(400)]
    public string Services { get; set; }
    
    [Required]
    [MaxLength(400)]
    public string Servers { get; set; }
    
    [Required]
    public TaskStatus.TaskStatus Status { get; set; }
}