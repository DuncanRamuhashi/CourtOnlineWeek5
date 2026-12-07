
using CourtOnlineWeek5.DTOs.CourtDTO;

using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Http.Json;

namespace CourtOnlineWeek5.Controllers
{
    public class CourtsController : Controller
    {
        private readonly HttpClient _httpClient;

        public CourtsController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("CourtOnlineAPI");
        }

        // Reusable API GET method.
        // Returns null when the API responds with 404.
        private async Task<T?> GetApiDataAsync<T>(string url)
        {
            using var response = await _httpClient.GetAsync(url);

            if (response.StatusCode == HttpStatusCode.NotFound)
                return default;

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<T>();
        }

        // GET: Courts
        // GET: api/Courts
        public async Task<IActionResult> Index()
        {
            var courts = await GetApiDataAsync<List<CourtDto>>(
                "api/Courts")
                ?? new List<CourtDto>();

            courts = courts
                .OrderBy(c => c.Name)
                .ToList();

            return View(courts);
        }

        // GET: Courts/Details/5
        // GET: api/Courts/5
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid court ID.");

            var court = await GetApiDataAsync<CourtDto>(
                $"api/Courts/{id}");

            if (court == null)
                return NotFound();

            return View(court);
        }

        // GET: Courts/Create
        public IActionResult Create()
        {
            return View(new CreateCourtDto());
        }

        // POST: Courts/Create
        // POST: api/Courts
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateCourtDto court)
        {
            if (ModelState.IsValid)
            {
                using var response = await _httpClient.PostAsJsonAsync(
                    "api/Courts",
                    court);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Court created successfully.";

                    return RedirectToAction(nameof(Index));
                }

                var error = await response.Content.ReadAsStringAsync();

                ModelState.AddModelError(
                    string.Empty,
                    string.IsNullOrWhiteSpace(error)
                        ? "Unable to create the court."
                        : error);
            }

            return View(court);
        }

        // GET: Courts/Edit/5
        // GET: api/Courts/5/edit
        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid court ID.");

            var court = await GetApiDataAsync<CourtDto>(
                $"api/Courts/{id}/edit");

            if (court == null)
                return NotFound();

            var updateDto = new UpdateCourtDto
            {
                Name = court.Name,
                Location = court.Location,
                CourtCode = court.CourtCode,
                CourtLevel = court.CourtLevel,
                Province = court.Province,
                Phone = court.Phone,
                Email = court.Email,
                Address = court.Address,
                IsActive = court.IsActive
            };

            return View(updateDto);
        }

        // POST: Courts/Edit/5
        // PUT: api/Courts/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            UpdateCourtDto court)
        {
            if (id <= 0)
                return BadRequest("Invalid court ID.");

            if (ModelState.IsValid)
            {
                using var response = await _httpClient.PutAsJsonAsync(
                    $"api/Courts/{id}",
                    court);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Court updated successfully.";

                    return RedirectToAction(nameof(Index));
                }

                if (response.StatusCode == HttpStatusCode.NotFound)
                    return NotFound();

                var error = await response.Content.ReadAsStringAsync();

                ModelState.AddModelError(
                    string.Empty,
                    string.IsNullOrWhiteSpace(error)
                        ? "Unable to update the court."
                        : error);
            }

            return View(court);
        }

        // GET: Courts/Delete/5
        // GET: api/Courts/5/delete
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid court ID.");

            var court = await GetApiDataAsync<CourtDto>(
                $"api/Courts/{id}/delete");

            if (court == null)
                return NotFound();

            ViewBag.Court = court;

            return View();
        }

        // POST: Courts/Delete/5
        // DELETE: api/Courts/5
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid court ID.");

            using var response = await _httpClient.DeleteAsync(
                $"api/Courts/{id}");

            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();

                TempData["Error"] = string.IsNullOrWhiteSpace(error)
                    ? "Cannot delete this court. Check whether judges or court cases are assigned."
                    : error;

                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = "Court deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}
