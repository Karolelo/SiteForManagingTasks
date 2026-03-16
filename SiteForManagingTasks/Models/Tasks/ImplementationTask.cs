using System.ComponentModel.DataAnnotations;
using TaskStatus = SiteForManagingTasks.Models.Enums.TaskStatus;
namespace SiteForManagingTasks.Models.Tasks;

public class ImplementationTask : AppTask
{
    [Required]
    [MaxLength(1000)]
    public string Content { get; set; }
    
    [Required]
    public TaskStatus Status { get; set; }
}