using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using SiteForManagingTasks.Models.Enums;
using SiteForManagingTasks.Models.Tasks;

namespace SiteForManagingTasks.Models.Users;

public class AppUser
{
    [Required]
    public int Id { get; set; }
    
    [Required]
    [StringLength(30, MinimumLength = 4)]
    public string Name { get; set; }
    
    [Required]
    public UserType Type { get; set; }
    
    public List<int> AssignedTaskIds { get; set; }
}