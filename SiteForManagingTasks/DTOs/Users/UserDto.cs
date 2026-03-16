namespace SiteForManagingTasks.DTOs.Users;

public record UserDto(int Id,string Name,string Type,List<int> TaskIds);
