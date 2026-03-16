using SiteForManagingTasks.Data;
using SiteForManagingTasks.DTOs.Users;
using SiteForManagingTasks.Models.Users;
using SiteForManagingTasks.Services.Interfaces;

namespace SiteForManagingTasks.Services.Implementations;

public class UserService(MockDataStore dataStore) : IUserService
{
    public List<UserDto> GetAllUsers()
    {
        return dataStore.Users
            .Select(u => new UserDto(u.Id, u.Name, u.Type.ToString(), u.AssignedTaskIds))
            .ToList();
    }
}