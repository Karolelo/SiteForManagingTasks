using SiteForManagingTasks.DTOs.Users;
using SiteForManagingTasks.Models.Users;

namespace SiteForManagingTasks.Services.Interfaces;

public interface IUserService
{
    List<UserDto> GetAllUsers();
}