using System.ComponentModel.DataAnnotations;

namespace SiteForManagingTasks.Models.Tasks;

public class MaintenanceTask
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
    public TaskStatus Status { get; set; }
}