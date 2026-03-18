using SiteForManagingTasks.DTOs.Users;

namespace SiteForManagingTasks.Services.Interfaces;

public interface IUserService
{
    List<UserDto> GetAllUsers();
}