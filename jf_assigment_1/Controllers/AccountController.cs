using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using jf_assigment_1.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace jf_assigment_1.Controllers;

public class AccountController(
    IHttpClientFactory httpClientFactory,
    IConfiguration configuration) : Controller
{
    private readonly string _apiBaseUrl = (configuration["ApiSettings:BaseUrl"] ?? "http://localhost:8000").TrimEnd('/');

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login()
    {
        return View(new AppUser());
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Login(AppUser user)
    {
        if (string.IsNullOrWhiteSpace(user.Email) || string.IsNullOrWhiteSpace(user.Password))
        {
            ModelState.AddModelError(string.Empty, "Email and password are required.");
            return View(user);
        }

        using var request = new HttpRequestMessage(HttpMethod.Post, $"{_apiBaseUrl}/auth/login")
        {
            Content = JsonContent.Create(new LoginRequest(user.Email, user.Password))
        };

        HttpResponseMessage response;
        try
        {
            response = await httpClientFactory.CreateClient().SendAsync(request);
        }
        catch (HttpRequestException)
        {
            ModelState.AddModelError(string.Empty, $"Unable to reach authentication service at {_apiBaseUrl}.");
            return View(user);
        }
        catch (TaskCanceledException)
        {
            ModelState.AddModelError(string.Empty, $"Authentication service timed out at {_apiBaseUrl}.");
            return View(user);
        }

        using (response)
        {
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                ModelState.AddModelError(string.Empty, "Invalid credentials.");
                return View(user);
            }

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError(string.Empty, response.StatusCode.ToString());
                return View(user);
            }

            RelayApiCookies(response);

            LoginResponse? loginResponse;
            try
            {
                loginResponse = await response.Content.ReadFromJsonAsync<LoginResponse>();
            }
            catch (NotSupportedException)
            {
                ModelState.AddModelError(string.Empty, "Authentication service returned an unsupported response.");
                return View(user);
            }
            catch (System.Text.Json.JsonException)
            {
                ModelState.AddModelError(string.Empty, "Authentication service returned an invalid response.");
                return View(user);
            }

            int userIdFromResponse = loginResponse?.UserId ?? 0;
            if (userIdFromResponse <= 0)
            {
                int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out userIdFromResponse);
            }

            if (loginResponse == null || userIdFromResponse <= 0 || string.IsNullOrWhiteSpace(loginResponse.Email))
            {
                ModelState.AddModelError(string.Empty, "Authentication service did not return a valid user profile.");
                return View(user);
            }

            var userId = userIdFromResponse;
            var firstName = loginResponse.FirstName;
            var lastName = loginResponse.LastName;
            var email = loginResponse.Email;
            var roles = loginResponse.Roles ?? [];

            List<Claim> claims =
            [
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(ClaimTypes.Name, $"{firstName} {lastName}".Trim()),
                new Claim(ClaimTypes.Email, email)
            ];

            claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

            ClaimsIdentity identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            ClaimsPrincipal principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
        }

        return RedirectToAction(nameof(Dashboard));
    }

    [Authorize]
    [HttpGet]
    public IActionResult Dashboard()
    {
        ViewBag.Username = User.FindFirstValue(ClaimTypes.Name);
        return View();
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult SignUp()
    {
        return View(new AppUser());
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> SignUp(AppUser user)
    {
        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(user.Email) || string.IsNullOrWhiteSpace(user.Password))
        {
            return View(user);
        }

        using var request = new HttpRequestMessage(HttpMethod.Post, $"{_apiBaseUrl}/auth/register")
        {
            Content = JsonContent.Create(new RegisterRequest(
                user.Email,
                user.Password,
                user.FirstName ?? string.Empty,
                user.LastName ?? string.Empty,
                user.PhoneNumber))
        };

        HttpResponseMessage response;
        try
        {
            response = await httpClientFactory.CreateClient().SendAsync(request);
        }
        catch (HttpRequestException)
        {
            ModelState.AddModelError(string.Empty, $"Unable to reach authentication service at {_apiBaseUrl}.");
            return View(user);
        }
        catch (TaskCanceledException)
        {
            ModelState.AddModelError(string.Empty, $"Authentication service timed out at {_apiBaseUrl}.");
            return View(user);
        }

        using (response)
        {
            if (response.StatusCode == HttpStatusCode.Conflict)
            {
                ModelState.AddModelError(nameof(user.Email), "Email is already in use.");
                return View(user);
            }

            if (!response.IsSuccessStatusCode)
            {
                string error = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError(string.Empty, string.IsNullOrWhiteSpace(error) ? "Unable to register user." : error);
                return View(user);
            }
        }

        return View("Results");
    }


    [Authorize(Roles = "ITAdmin")]
    [HttpPost]
    public async Task<IActionResult> GetUsers()
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, $"{_apiBaseUrl}/user/all");
        if (Request.Headers.TryGetValue("Cookie", out var cookieHeader))
        {
            request.Headers.TryAddWithoutValidation("Cookie", cookieHeader.ToString());
        }

        try
        {
            using var response = await httpClientFactory.CreateClient().SendAsync(request);
            
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.message = $"Error fetching users: {response.StatusCode}";
                return View("Results");
            }

            UserSummaryResponse[]? users = await response.Content.ReadFromJsonAsync<UserSummaryResponse[]>();
            return View("Users", users ?? []);
        }
        catch (HttpRequestException ex)
        {
            ViewBag.message = $"Unable to reach user service: {ex.Message}";
            return View("Results");
        }
        catch (System.Text.Json.JsonException ex)
        {
            ViewBag.message = $"Invalid response from user service: {ex.Message}";
            return View("Results");
        }
        catch (Exception ex)
        {
            ViewBag.message = $"Error fetching users: {ex.Message}";
            return View("Results");
        }
    }


    [Authorize]
    [HttpGet]
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, $"{_apiBaseUrl}/auth/logout");
        if (Request.Headers.TryGetValue("Cookie", out var cookieHeader))
        {
            request.Headers.TryAddWithoutValidation("Cookie", cookieHeader.ToString());
        }

        try
        {
            using var response = await httpClientFactory.CreateClient().SendAsync(request);
            RelayApiCookies(response);
        }
        catch (HttpRequestException)
        {
            // If API is unavailable, proceed with local sign-out so the user can still end the frontend session.
        }
        catch (TaskCanceledException)
        {
            // If API request times out, proceed with local sign-out so the user can still end the frontend session.
        }

        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }

    private void RelayApiCookies(HttpResponseMessage response)
    {
        if (!response.Headers.TryGetValues("Set-Cookie", out var cookieValues))
        {
            return;
        }

        foreach (string cookieValue in cookieValues)
        {
            Response.Headers.Append("Set-Cookie", cookieValue);
        }
    }

    private sealed record RegisterRequest(string Email, string Password, string FirstName, string LastName, string? PhoneNumber);
    private sealed record LoginRequest(string Email, string Password);
    private sealed class LoginResponse
    {
        public int UserId { get; init; }
        public string FirstName { get; init; } = string.Empty;
        public string LastName { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public string[] Roles { get; init; } = [];
    }
}
