using System.Diagnostics.CodeAnalysis;
using SiteForManagingTasks.Models.Enums;
using SiteForManagingTasks.Models.Tasks;

namespace SiteForManagingTasks.Models.Users;

public class AppUser
{
    public int Id { get; set; }
    public string Name { get; set; }
    public UserType Type { get; set; }
    public List<AppTask> AssignedTaskIds { get; set; }
}