using jf_assigment_1.Models;
using jf_assigment_1.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace jf_assigment_1.Controllers
{
    [Route("loan")]
    public class LoanController(IEquimentRepostiory equipmentRepository, IHttpClientFactory httpClientFactory, IConfiguration configuration) : Controller
    {
        private readonly string _apiBaseUrl = (configuration["ApiSettings:BaseUrl"] ?? "http://localhost:8000").TrimEnd('/');



        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Index()
        {

            var Id = User.FindFirstValue(ClaimTypes.NameIdentifier);
            using var request = new HttpRequestMessage(HttpMethod.Get, $"{_apiBaseUrl}/api/loan/user/{Id}");

            try
            {
                using HttpResponseMessage response = await httpClientFactory.CreateClient().SendAsync(request);
                if (response.IsSuccessStatusCode)
                {
                    var loans = await response.Content.ReadFromJsonAsync<List<Loan>>();
                    return View(loans);
                }
                else
                {
                    string details = await response.Content.ReadAsStringAsync();
                    ViewBag.message = $"Failed to retrieve loan list: {Id} {request.RequestUri} {(int)response.StatusCode} {response.StatusCode}. {details}";
                    return View("Results");
                }

            }
            catch (Exception ex)
            {
                ViewBag.message = $"Error connecting to API: {ex.Message}";
                return View("Results");

                
            }
        }


        [HttpPost]
        [Authorize]
        [Route("checkout/{equipmentId:int}")]
        public async Task<IActionResult> Checkout(int equipmentId)
        {
            var Id = User.FindFirstValue(ClaimTypes.NameIdentifier);
            using var request = new HttpRequestMessage(HttpMethod.Post, $"{_apiBaseUrl}/api/loan/checkout/{equipmentId}/user/{Id}");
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
                    ViewBag.message = $"Failed to checkout equipment: {Id} {request.RequestUri} {(int)response.StatusCode} {response.StatusCode}. {details}";
                    return View("Results");
                }
            }
            catch (Exception ex)
            {
                ViewBag.message = $"Error connecting to API: {ex.Message}";
                return View("Results");
            }
        }


        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Return(int loanId)
        {
            var Id = User.FindFirstValue(ClaimTypes.NameIdentifier);
            using var request = new HttpRequestMessage(HttpMethod.Post, $"{_apiBaseUrl}/api/loan/checkin/{loanId}/user/{Id}");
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
                    ViewBag.message = $"Failed to return equipment: {Id} {request.RequestUri} {(int)response.StatusCode} {response.StatusCode}. {details}";
                    return View("Results");
                }
            }
            catch (Exception ex)
            {
                ViewBag.message = $"Error connecting to API: {ex.Message}";
                return View("Results");
            }
        }


        [HttpPost]
        [Authorize]
        [Route("GetAll")]
        public async Task<IActionResult> GetAll(int loanId)
        {
            var Id = User.FindFirstValue(ClaimTypes.NameIdentifier);
            using var request = new HttpRequestMessage(HttpMethod.Post, $"{_apiBaseUrl}/api/loan/all");
            if (Request.Headers.TryGetValue("Cookie", out var cookieHeader))
            {
                request.Headers.TryAddWithoutValidation("Cookie", cookieHeader.ToString());
            }
            try
            {
                using HttpResponseMessage response = await httpClientFactory.CreateClient().SendAsync(request);
                if (response.IsSuccessStatusCode)
                {
                    IEnumerable<LoanSummaryResponse> loans = await response.Content.ReadFromJsonAsync<IEnumerable<LoanSummaryResponse>>();

                    return View("loans", loans);
                }
                else
                {
                    string details = await response.Content.ReadAsStringAsync();
                    ViewBag.message = $"Failed to renew loan: {Id} {request.RequestUri} {(int)response.StatusCode} {response.StatusCode}. {details}";
                    return View("Results");
                }
            }
            catch (Exception ex)
            {
                ViewBag.message = $"Error connecting to API: {ex.Message}";
                return View("Results");
            }
        }

        [HttpGet]
        [Authorize]
        [Route("details/{id:int}")]
        public async Task<IActionResult> Details(int id)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, $"{_apiBaseUrl}/api/loan/{id}");
            try
            {
                using HttpResponseMessage response = await httpClientFactory.CreateClient().SendAsync(request);
                if (response.IsSuccessStatusCode)
                {
                    IEnumerable<Loan> loans = await response.Content.ReadFromJsonAsync<IEnumerable<Loan>>();
                    return View(loans);
                }
                else
                {
                    string details = await response.Content.ReadAsStringAsync();
                    ViewBag.message = $"Failed to retrieve loan details: {(int)response.StatusCode} {response.StatusCode}. {details}";
                    return View("Results");
                }
            }
            catch (Exception ex)
            {
                ViewBag.message = $"Error connecting to API: {ex.Message}";
                return View("Results");

            }



        }



       
    }
}
