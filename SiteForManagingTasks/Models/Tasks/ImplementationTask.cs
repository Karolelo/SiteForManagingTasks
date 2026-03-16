using System.ComponentModel.DataAnnotations;

namespace SiteForManagingTasks.Models.Tasks;

public class ImplementationTask
{
    [Required]
    [MaxLength(1000)]
    public string Content { get; set; }
    
    [Required]
    public TaskStatus Status { get; set; }
}