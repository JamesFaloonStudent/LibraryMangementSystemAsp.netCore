using System.Security.Claims;
using jf_assigment_1.Models;
using jf_assigment_1.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace IT_ASSET_API.Controllers;

[ApiController]
[Route("auth")]
public class AuthController(
    UserManager<AppUser> userManager,
    SignInManager<AppUser> signInManager) : ControllerBase
{



    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Password) ||
            string.IsNullOrWhiteSpace(request.FirstName) ||
            string.IsNullOrWhiteSpace(request.LastName))
        {
            return BadRequest(new { message = "Required registration fields are missing." });
        }

        AppUser? existing = await userManager.FindByEmailAsync(request.Email);
        if (existing != null)
        {
            return Conflict(new { message = "Email is already in use." });
        }

        Patron user = new Patron
        {
            UserName = request.Email,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            PhoneNumber = request.PhoneNumber
        };

        IdentityResult createResult = await userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            return BadRequest(new { message = string.Join("; ", createResult.Errors.Select(e => e.Description)) });
        }

        IdentityResult roleResult = await userManager.AddToRoleAsync(user, AppRoles.Patron);
        if (!roleResult.Succeeded)
        {
            return BadRequest(new { message = string.Join("; ", roleResult.Errors.Select(e => e.Description)) });
        }

        return Ok();
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new { message = "Email and password are required." });
        }

        AppUser? user = await userManager.FindByEmailAsync(request.Email);
        if (user == null)
        {
            return Unauthorized(new { message = "Invalid credentials." });
        }

        Microsoft.AspNetCore.Identity.SignInResult result = await signInManager.PasswordSignInAsync(user, request.Password, true, false);
        if (!result.Succeeded)
        {
            return Unauthorized(new { message = "Invalid credentials." });
        }

        var roles = await userManager.GetRolesAsync(user);
        return Ok(new LoginResponse(user.Id, user.FirstName ?? string.Empty, user.LastName ?? string.Empty, user.Email ?? string.Empty, roles.ToArray()));
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return Ok();
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        string? email = User.FindFirstValue(ClaimTypes.Email);
        if (string.IsNullOrWhiteSpace(email))
        {
            return Unauthorized();
        }

        AppUser? user = await userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return NotFound();
        }

        var roles = await userManager.GetRolesAsync(user);
        return Ok(new LoginResponse(user.Id, user.FirstName ?? string.Empty, user.LastName ?? string.Empty, user.Email ?? string.Empty, roles.ToArray()));
    }

    [Authorize(Roles = AppRoles.ITAdmin)]
    [HttpGet("admin-check")]
    public IActionResult AdminCheck()
    {
        return Ok(new { message = "ITAdmin access confirmed." });
    }

    public sealed record RegisterRequest(string Email, string Password, string FirstName, string LastName, string? PhoneNumber);
    public sealed record LoginRequest(string Email, string Password);
    public sealed record LoginResponse(int UserId, string FirstName, string LastName, string Email, string[] Roles);
}
