using Microsoft.AspNetCore.Mvc;
using SiteForManagingTasks.Services.Interfaces;

namespace SiteForManagingTasks.Controllers;
[ApiController]
[Route("api/[controller]")]
public class UserController(IUserService userService) : ControllerBase
{
    [HttpGet]
    public IActionResult GetAllUsers()
    {
        var result = userService.GetAllUsers();
        return Ok(result);
    }
}