using jf_assigment_1.Models;
using jf_assigment_1.Security;
using jf_assigment_1.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
namespace IT_ASSET_API.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class UserController(IUserRepository userRepo, UserManager<AppUser> userManager) : ControllerBase
{
    [Authorize(Roles = AppRoles.ITAdmin)]
    [HttpPost("/user/all")]

    public IEnumerable<UserSummaryResponse> Index()
    {
        return userRepo.GetAllUsers().Select(user => new UserSummaryResponse(
            user.Id,
            user.FirstName ?? string.Empty,
            user.LastName ?? string.Empty,
            user.Email ?? string.Empty,
            user.PhoneNumber,
            user.UserName ?? string.Empty));
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId);
        var email = User.FindFirstValue(ClaimTypes.Email) ?? string.Empty;
        var name = User.FindFirstValue(ClaimTypes.Name) ?? string.Empty;

        return Ok(new
        {
            UserId = userId,
            Name = name,
            Email = email
        });
    }


    [Authorize]
    [HttpPut("{id:int}/contact-security")]
    public async Task<IActionResult> UpdatePasswordAndPhoneNumber(int id, [FromBody] UserUpdateRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Password) || string.IsNullOrWhiteSpace(request.UserName))
        {
            return BadRequest(new { message = "Username and password are required." });
        }

        AppUser? user = await userManager.FindByIdAsync(id.ToString());
        if (user == null)
        {
            return NotFound(new { message = "User not found." });
        }

        user.UserName = request.UserName;
        user.Email = request.UserName;
        var updateResult = await userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            return BadRequest(new { message = string.Join("; ", updateResult.Errors.Select(e => e.Description)) });
        }

        var resetToken = await userManager.GeneratePasswordResetTokenAsync(user);
        var passwordResult = await userManager.ResetPasswordAsync(user, resetToken, request.Password);
        if (!passwordResult.Succeeded)
        {
            return BadRequest(new { message = string.Join("; ", passwordResult.Errors.Select(e => e.Description)) });
        }

        return Ok(new UserUpdateResponse(user.Id, user.UserName ?? string.Empty));
    }


    public sealed record UserUpdateRequest(string Password, string UserName);
    public sealed record UserUpdateResponse(int UserId, string UserName);
}
