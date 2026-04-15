using System.Security.Claims;
using jf_assigment_1.Database;
using jf_assigment_1.Models;
using jf_assigment_1.Security;
using jf_assigment_1.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace IT_ASSET_API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NotificationsController(LibraryMangementDbContext dbContext, INotificationService notificationService) : ControllerBase
{

    [HttpPost]
    [Route("generate")]
    [Authorize(Roles = "ITAdmin")]
    public async Task<IActionResult> GenerateNotifications()
    {
        try
        {
            await notificationService.GenerateNotifications();
            return Ok(new { message = "Notifications generated successfully." });
        }
        catch (Exception ex)
        {
            // Log the exception (not implemented here)
            return StatusCode(500, new { message = "An error occurred while generating notifications.", details = ex.Message });
        }
    }


    [HttpPost]
    [Authorize]
    [Route("read/{notificationId}")]
    public async Task<IActionResult> MarkNotificationsAsRead(int notificationId)
    {
        try
        {
            await notificationService.MarkAsRead(notificationId);
            return Ok(new { message = "Notifications marked as read." });
        }
        catch (Exception ex)
        {
            // Log the exception (not implemented here)
            return StatusCode(500, new { message = "An error occurred while marking notifications as read.", details = ex.Message });
        }
    }

    [HttpGet]
    [Route("user/{userId}")]
    public async Task<IActionResult> GetUserNotifications(int userId)
    {
        try
        {
            var notifications = await notificationService.GetUserNotifications(userId);
            return Ok(notifications);          
        }
        catch (Exception ex)
        {
            // Log the exception (not implemented here)
            return StatusCode(500, new { message = "An error occurred while retrieving notifications.", details = ex.Message });
        }
    }

}
