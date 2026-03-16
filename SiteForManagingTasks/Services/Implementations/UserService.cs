using SiteForManagingTasks.Data;
using SiteForManagingTasks.Models.Users;
using SiteForManagingTasks.Services.Interfaces;

namespace SiteForManagingTasks.Services.Implementations;

public class UserService(MockDataStore dataStore) : IUserService
{
    public  List<AppUser> GetAllUsers()
    {
        return dataStore.Users.ToList();
    }
}