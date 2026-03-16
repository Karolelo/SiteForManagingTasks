namespace SiteForManagingTasks.DTOs.Api;

public class AssignTasksResult
{
    public bool Success { get; set; }
    public List<string> Errors { get; set; } = [];

    public static AssignTasksResult Ok() 
        => new() { Success = true };

    public static AssignTasksResult Fail(params string[] errors)
        => new() { Success = false, Errors = [..errors] };
}