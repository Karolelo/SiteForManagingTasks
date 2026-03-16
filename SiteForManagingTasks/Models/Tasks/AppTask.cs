using System.ComponentModel.DataAnnotations;
using SiteForManagingTasks.Models.Enums;

namespace SiteForManagingTasks.Models.Tasks;

public class AppTask
{
    [Required]
    public int Id { get; set; }
    
    [Required]
    [MaxLength(40)]
    public string Title { get; set; }
    
    [Required]
    [MaxLength(120)]
    public string ShortDescription { get; set; }
    
    [Required]
    [Range(1,5)]
    public int Difficulty { get; set; }
    
    [Required]
    public TaskType Type { get; set; }
    
    [Required]
    public bool IsAssigned { get; set; } = false;
    
    public int? AssignedUserId { get; set; }
}