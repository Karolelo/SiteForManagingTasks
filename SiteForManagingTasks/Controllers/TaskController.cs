using Microsoft.AspNetCore.Mvc;
using SiteForManagingTasks.Services.Interfaces;

namespace SiteForManagingTasks.Controllers;
[ApiController]
[Route("api/[controller]")]
public class TaskController(ITaskService taskService) : ControllerBase
{
    [HttpGet("user/{userId}")]
    public IActionResult GetUserTasks([FromRoute] int userId,[FromQuery] int pageNumber = 0)
    {
        var tasks = taskService.GetUserTasks(userId, pageNumber);
        return Ok(tasks);
    }

    [HttpGet("user/available/{userId}")]
    public IActionResult GetAvailableTasksForUser([FromRoute] int userId, [FromQuery] int pageNumber = 0)
    {
        var tasks = taskService.GetAvailableTasksForUser(userId, pageNumber);
        return Ok(tasks);
    }

    [HttpPost("user/assigned/{userId}")]
    public IActionResult AssignedTaskToUser([FromRoute] int userId,[FromBody] List<int> tasksIds)
    {
        var result = taskService.AssignTasks(userId, tasksIds);
        return result.Success
            ? Ok(result)
            : BadRequest(result);
    }
    
}