using System.ComponentModel.DataAnnotations;
using TaskStatus = SiteForManagingTasks.Models.Enums;
namespace SiteForManagingTasks.Models.Tasks;

public class ImplementationTask : AppTask
{
    [Required]
    [MaxLength(1000)]
    public string Content { get; set; }
    
    [Required]
    public TaskStatus.TaskStatus Status { get; set; }
}