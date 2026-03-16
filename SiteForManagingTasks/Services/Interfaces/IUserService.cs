using SiteForManagingTasks.Models.Users;

namespace SiteForManagingTasks.Services.Interfaces;

public interface IUserService
{
    List<AppUser> GetAllUsers();
}