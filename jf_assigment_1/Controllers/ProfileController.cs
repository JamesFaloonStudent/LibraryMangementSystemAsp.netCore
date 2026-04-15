using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using jf_assigment_1.Models;
using jf_assigment_1.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace jf_assigment_1.Controllers
{
    [Authorize]
    public class ProfileController(
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration) : Controller
    {
        private readonly string _apiBaseUrl = (configuration["ApiSettings:BaseUrl"] ?? "http://localhost:8000").TrimEnd('/');

        [HttpGet]
        public IActionResult Index()
        {
            return View(new AppUser());
        }


        [HttpPost]
        public async Task<IActionResult> Update(AppUser user)
        {
            if (string.IsNullOrWhiteSpace(user.Password) || string.IsNullOrWhiteSpace(user.UserName))
            {
                ViewBag.IsError = true;
                ViewBag.Message = "Username and password cannot be empty.";
                return View("Index", user);
            }

            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int userId) || userId <= 0)
            {
                ViewBag.IsError = true;
                ViewBag.Message = "Unable to identify the logged-in user.";
                return View("Index", user);
            }

            using var request = new HttpRequestMessage(HttpMethod.Put, $"{_apiBaseUrl}/api/User/{userId}/contact-security")
            {
                Content = JsonContent.Create(new UpdateContactSecurityRequest(user.Password, user.UserName))
            };

            if (Request.Headers.TryGetValue("Cookie", out var cookieHeader))
            {
                request.Headers.TryAddWithoutValidation("Cookie", cookieHeader.ToString());
            }

            HttpResponseMessage response;
            try
            {
                response = await httpClientFactory.CreateClient().SendAsync(request);
            }
            catch (HttpRequestException)
            {
                ViewBag.IsError = true;
                ViewBag.Message = $"Unable to reach authentication service at {_apiBaseUrl}.";
                return View("Index", user);
            }
            catch (TaskCanceledException)
            {
                ViewBag.IsError = true;
                ViewBag.Message = $"Authentication service timed out at {_apiBaseUrl}.";
                return View("Index", user);
            }

            using (response)
            {
                if (response.IsSuccessStatusCode)
                {
                    ViewBag.IsError = false;
                    ViewBag.Message = "Profile updated successfully.";
                    return View("Index", new AppUser());
                }

                string message = response.StatusCode switch
                {
                    HttpStatusCode.BadRequest => await GetApiErrorMessageAsync(response, "Username or password is invalid."),
                    HttpStatusCode.Unauthorized => "Please sign in again.",
                    HttpStatusCode.Forbidden => "You are not authorized to update this profile.",
                    HttpStatusCode.NotFound => "User not found.",
                    _ => $"Profile update failed ({(int)response.StatusCode})."
                };

                ViewBag.IsError = true;
                ViewBag.Message = message;
                return View("Index", user);
            }
        }

        private static async Task<string> GetApiErrorMessageAsync(HttpResponseMessage response, string fallback)
        {
            try
            {
                ApiErrorResponse? error = await response.Content.ReadFromJsonAsync<ApiErrorResponse>();
                if (!string.IsNullOrWhiteSpace(error?.Message))
                {
                    return error.Message;
                }
            }
            catch (NotSupportedException)
            {
            }
            catch (System.Text.Json.JsonException)
            {
            }

            string raw = await response.Content.ReadAsStringAsync();
            return string.IsNullOrWhiteSpace(raw) ? fallback : raw;
        }

        private sealed record UpdateContactSecurityRequest(string Password, string UserName);
        private sealed record ApiErrorResponse(string? Message);
    }
}
