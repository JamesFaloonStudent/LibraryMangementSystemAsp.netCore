using jf_assigment_1.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;


namespace jf_assigment_1.Controllers;

public class EquipmentController(IEquimentRepostiory repo, IHttpClientFactory httpClientFactory, IConfiguration configuration) : Controller
{

    private readonly string _apiBaseUrl = (configuration["ApiSettings:BaseUrl"] ?? "http://localhost:8000").TrimEnd('/');

    public IActionResult Index()
    {

        return View(repo.GetAvailableEquiment());
        
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }


    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        if (id <= 0)
        {
            ViewBag.message = "Invalid equipment id.";
            return View("Results");
        }

        using var request = new HttpRequestMessage(HttpMethod.Get, $"{_apiBaseUrl}/api/equipment/{id}");
        if (Request.Headers.TryGetValue("Cookie", out var cookieHeader))
        {
            request.Headers.TryAddWithoutValidation("Cookie", cookieHeader.ToString());
        }

        try
        {
            using HttpResponseMessage response = await httpClientFactory.CreateClient().SendAsync(request);
            if (response.IsSuccessStatusCode)
            {
                Models.Equipment? equipment = await response.Content.ReadFromJsonAsync<Models.Equipment>();
                if (equipment == null)
                {
                    ViewBag.message = "Equipment details response was empty.";
                    return View("Results");
                }

                return View(equipment);
            }

            string details = await response.Content.ReadAsStringAsync();
            ViewBag.message = $"Failed to retrieve equipment details: {(int)response.StatusCode} {response.StatusCode}. {details}";
            return View("Results");
        }
        catch (HttpRequestException ex)
        {
            ViewBag.message = $"Error connecting to API: {ex.Message}";
            return View("Results");
        }
        catch (TaskCanceledException)
        {
            ViewBag.message = "Request to API timed out.";
            return View("Results");
        }
    }


    [HttpPost]
    [Authorize(Roles = "ITAdmin")]
    [Route("Equipment/Update/{id}")]
    public async Task<IActionResult> Update(int id, Equipment equipment)
    {



        using var request = new HttpRequestMessage(HttpMethod.Patch, $"{_apiBaseUrl}/api/equipment/{id}")
        {
            Content = new StringContent(System.Text.Json.JsonSerializer.Serialize(equipment), System.Text.Encoding.UTF8, "application/json")
        };
        if (Request.Headers.TryGetValue("Cookie", out var cookieHeader))
        {
            request.Headers.TryAddWithoutValidation("Cookie", cookieHeader.ToString());
        }
        try
        {
            using HttpResponseMessage response = await httpClientFactory.CreateClient().SendAsync(request);
            ViewBag.message = response.IsSuccessStatusCode ? "Equipment updated successfully!" : $"Failed to update equipment: {(int)response.StatusCode} {response.StatusCode}.";
        }
        catch (HttpRequestException ex)
        {
            ViewBag.message = $"Error connecting to API: {ex.Message}";
        }
        catch (TaskCanceledException)
        {
            ViewBag.message = "Request to API timed out.";
        }
        return View("Results");
    }

    [HttpGet]
    [Authorize(Roles = "ITAdmin")]
    public async Task<IActionResult> Update(int id)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, $"{_apiBaseUrl}/api/equipment/{id}");
        if (Request.Headers.TryGetValue("Cookie", out var cookieHeader))
        {
            request.Headers.TryAddWithoutValidation("Cookie", cookieHeader.ToString());
        }


        try
        {
            using HttpResponseMessage response = await httpClientFactory.CreateClient().SendAsync(request);
            if (response.IsSuccessStatusCode)
            {
                Models.Equipment? equipment = await response.Content.ReadFromJsonAsync<Models.Equipment>();
                if (equipment == null)
                {
                    ViewBag.message = "Equipment details response was empty.";
                    return View("Results");
                }
                return View(equipment);
            }


            string details = await response.Content.ReadAsStringAsync();
            ViewBag.message = $"Failed to retrieve equipment details: {(int)response.StatusCode} {response.StatusCode}. {details}";
            return View("Results");
        }
        catch (HttpRequestException ex)
        {
            ViewBag.message = $"Error connecting to API: {ex.Message}";
            return View("Results");
        }
        catch (TaskCanceledException)
        {
            ViewBag.message = "Request to API timed out.";
            return View("Results");
        }
    }



    [HttpPost]
    [Authorize(Roles = "ITAdmin")]
    public async Task<IActionResult> Delete(int id)
    {
        using var request = new HttpRequestMessage(HttpMethod.Delete, $"{_apiBaseUrl}/api/equipment/{id}");

        if (Request.Headers.TryGetValue("Cookie", out var cookieHeader))
        {
            request.Headers.TryAddWithoutValidation("Cookie", cookieHeader.ToString());
        }
        try
        {
            using HttpResponseMessage response = await httpClientFactory.CreateClient().SendAsync(request);
            ViewBag.message = response.IsSuccessStatusCode ? "Equipment deleted successfully!" : $"Failed to delete equipment: {(int)response.StatusCode} {response.StatusCode}.";
        }
        catch (HttpRequestException ex)
        {
            ViewBag.message = $"Error connecting to API: {ex.Message}";
        }
        catch (TaskCanceledException)
        {
            ViewBag.message = "Request to API timed out.";
        }
        return View("Results");
    }

        [HttpPost]
        [Authorize(Roles = "ITAdmin")]
        public async Task<IActionResult> CreateAsync(Equipment equipment)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, $"{_apiBaseUrl}/api/equipment/create")
            {
                Content = new StringContent(System.Text.Json.JsonSerializer.Serialize(equipment), System.Text.Encoding.UTF8, "application/json")

            };
            if (Request.Headers.TryGetValue("Cookie", out var cookieHeader))
            {
                request.Headers.TryAddWithoutValidation("Cookie", cookieHeader.ToString());
            }

            HttpResponseMessage response;
            try
            {
                response = await httpClientFactory.CreateClient().SendAsync(request);
                ViewBag.message = response.IsSuccessStatusCode ? "Equipment created successfully!" : $"Failed to create equipment: {response.ReasonPhrase}";
            }
            catch (Exception ex)
            {
                ViewBag.message = $"Error connecting to API: {ex.Message}";
            }


            return View("Results");
        }


        

    }


