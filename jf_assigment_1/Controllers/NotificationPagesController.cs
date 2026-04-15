using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Security.Claims;

namespace jf_assigment_1.Controllers;

public class NotificationPagesController(IConfiguration configuration, IHttpClientFactory httpClientFactory) : Controller
{


    private readonly string _apiBaseUrl = (configuration["ApiSettings:BaseUrl"] ?? "http://localhost:8000").TrimEnd('/');



    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Read(int notificationId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        using var request = new HttpRequestMessage(HttpMethod.Post, $"{_apiBaseUrl}/api/notifications/read/{notificationId}");
        if (Request.Headers.TryGetValue("Cookie", out var cookieHeader))
        {
            request.Headers.TryAddWithoutValidation("Cookie", cookieHeader.ToString());
        }
        try
        {
            using HttpResponseMessage response = await httpClientFactory.CreateClient().SendAsync(request);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            else
            {
                string details = await response.Content.ReadAsStringAsync();
                ViewBag.Message = $"Failed to mark notifications as read: {(int)response.StatusCode} {response.StatusCode}. {details}";
                return View("Results");
            }
        }
        catch (Exception ex)
        {
            ViewBag.Message = $"Error connecting to API: {ex.Message}";
            return View("Results");
        }
    }
    
    [HttpPost]
    [Authorize(Roles = "ITAdmin")]
    public async Task<IActionResult> Generate()
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, $"{_apiBaseUrl}/api/notifications/generate");
        if (Request.Headers.TryGetValue("Cookie", out var cookieHeader))
        {
            request.Headers.TryAddWithoutValidation("Cookie", cookieHeader.ToString());
        }
        try
        {
            using HttpResponseMessage response = await httpClientFactory.CreateClient().SendAsync(request);
            if (response.IsSuccessStatusCode)
            {
                ViewBag.Message = "Notifications generated successfully.";
                return View("Results");
            }
            else
            {
                string details = await response.Content.ReadAsStringAsync();
                ViewBag.Message = $"Failed to generate notifications: {(int)response.StatusCode} {response.StatusCode}. {details}";
                return View("Results");
            }

        }
        catch (Exception ex)
        {
            ViewBag.Message = $"Error connecting to API: {ex.Message}";


            return View();
        }

    }


    public async Task<IActionResult> Index()
    {
        var id = User.FindFirstValue(ClaimTypes.NameIdentifier);
        using var request = new HttpRequestMessage(HttpMethod.Get, $"{_apiBaseUrl}/api/notifications/user/{id}");
        if (Request.Headers.TryGetValue("Cookie", out var cookieHeader))
        {
            request.Headers.TryAddWithoutValidation("Cookie", cookieHeader.ToString());
        }

        HttpClient client = httpClientFactory.CreateClient();

        try
        {
            using HttpResponseMessage response = await client.SendAsync(request);
            if (response.IsSuccessStatusCode)
            {
                var notifications = await response.Content.ReadFromJsonAsync<List<Notification>>();
                return View(notifications ?? []);
            }
            else
            {
                string details = await response.Content.ReadAsStringAsync();
                ViewBag.Message = $"Failed to retrieve notifications: {(int)response.StatusCode} {response.StatusCode}. {details}";
                return View("Results");
            }

        }
        catch (Exception ex)
        {
            ViewBag.Message = $"Error connecting to API: {ex.Message}";
            return View(new List<Notification>());
        }
    }
}
