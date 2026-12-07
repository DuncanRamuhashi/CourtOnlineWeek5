
using CourtOnlineWeek5.DTOs.DashboardDTO;

using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace CourtOnlineWeek5.Controllers
{
    public class HomeController : Controller
    {
        private readonly HttpClient _httpClient;

        public HomeController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("CourtOnlineAPI");
        }

        // GET: Home/Index
        public async Task<IActionResult> Index()
        {

                // Request dashboard information from the API
                var dashboard = await _httpClient
                    .GetFromJsonAsync<DashboardDto>("api/Home");

                if (dashboard == null)
                    return StatusCode(500);

                return View(dashboard);
       
        }

        // GET: Home/Privacy
        public IActionResult Privacy()
        {
            return View();
        }

        // GET: Home/Error
        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}
