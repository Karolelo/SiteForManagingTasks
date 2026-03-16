using SiteForManagingTasks.DTOs.Api;
using SiteForManagingTasks.Models.Enums;
using SiteForManagingTasks.Models.Tasks;
using SiteForManagingTasks.Models.Users;

namespace SiteForManagingTasks.Validator;

public class AssignmentValidator : IAssignmentValidator
{
    //stałe wyznaczające wymagania
    private const double MinHard = 0.1;
    private const double MaxHard = 0.3;

    private const double MaxEasy = 0.5;

    private const int MinTasks = 5;
    private const int MaxTasks = 11;

    private const int MaxTasksToAssignAtOnce = 5;
    
    public AssignTasksResult Validate(AppUser user, List<AppTask> currentTasks, List<AppTask> tasksToAssigned)
    {
        var errors = new List<string>();
        
        ValidateTaskTypesForUser(user,tasksToAssigned,errors);
        ValidateTasksAreNotAssigned(tasksToAssigned,errors);
        ValidateAssignBatchSize(tasksToAssigned,errors);
        
        List<AppTask> allTasks = [..currentTasks, ..tasksToAssigned];
        ValidateTotalCount(allTasks,errors);
        ValidateEasyTasksPercentage(allTasks,errors);
        ValidateHardTasksPercentage(allTasks,errors);
        
        
        return errors.Count == 0 ? AssignTasksResult.Ok() : AssignTasksResult.Fail(errors.ToArray());
    }
    
    //metody do walidowania
    
     private static void ValidateTaskTypesForUser(
        AppUser user,
        List<AppTask> tasksToAssign,
        List<string> errors)
    {
        if (user.Type != UserType.Developer) return;

        var forbidden = tasksToAssign
            .Where(t => t.Type != TaskType.Implementation)
            .ToList();

        if (forbidden.Count != 0)
            errors.Add(
                $"Programist can't have assigned task like Maintenance etc ... " +
                $"Tasks that are forbidden: [{string.Join(", ", forbidden.Select(t => t.Title))}].");
    }

    private static void ValidateTasksAreNotAssigned(
        List<AppTask> tasksToAssign,
        List<string> errors)
    {
        var alreadyTaken = tasksToAssign
            .Where(t => t.IsAssigned)
            .ToList();

        if (alreadyTaken.Count != 0)
            errors.Add(
                $"Tasks [{string.Join(", ", alreadyTaken.Select(t => t.Title))}] " +
                $"are assigned to user.");
    }

    private static void ValidateTotalCount(
        List<AppTask> allTasks,
        List<string> errors)
    {
        int total = allTasks.Count;

        if (total < MinTasks)
            errors.Add(
                $"User need to have at least {MinTasks} tasks " +
                $"(after assigned he got: {total}).");

        if (total > MaxTasks)
            errors.Add(
                $"User cannot have more than {MaxTasks} tasks " +
                $"(after assigned he got: {total}).");
    }

    private static void ValidateHardTasksPercentage(
        List<AppTask> allTasks,
        List<string> errors)
    {
        int total = allTasks.Count;
        if (total == 0) return;

        int hardCount = allTasks.Count(t => t.Difficulty >= 4);
        double hardPercent = (double)hardCount / total;

        if (hardPercent < MinHard)
            errors.Add(
                $"User need to have (scale 4-5): {hardPercent:P0}. " +
                $"Min is {MinHard:P0}.");

        if (hardPercent > MaxHard)
            errors.Add(
                $"Too many (scale 4-5): {hardPercent:P0}. " +
                $"Max is {MaxHard:P0}.");
    }

    private static void ValidateEasyTasksPercentage(
        List<AppTask> allTasks,
        List<string> errors)
    {
        int total = allTasks.Count;
        if (total == 0) return;

        int easyCount = allTasks.Count(t => t.Difficulty <= 2);
        double easyPercent  = (double)easyCount / total;

        if (easyPercent > MaxEasy)
            errors.Add(
                $"Too many (scale 1-2): {easyPercent:P0}. " +
                $"Max is {MaxEasy:P0}.");
    }
    
    private static void ValidateAssignBatchSize(
        List<AppTask> tasksToAssign,
        List<string> errors)
    {
        if (tasksToAssign.Count > MaxTasksToAssignAtOnce)
            errors.Add(
                $"Cannot assign more than {MaxTasksToAssignAtOnce} tasks at once " +
                $"(requested: {tasksToAssign.Count}).");
    }
    
}