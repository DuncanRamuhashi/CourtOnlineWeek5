
using CourtOnlineWeek5.DTOs.JudgeDTO;
using CourtOnlineWeek5.DTOs.CourtDTO;

using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Http.Json;

namespace CourtOnlineWeek5.Controllers
{
    public class JudgesController : Controller
    {
        private readonly HttpClient _httpClient;

        public JudgesController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("CourtOnlineAPI");
        }

        private const string JudgeApiUrl = "api/JudgeService";
        private const string CourtApiUrl = "api/Courts";

        // GET: Judges
        public async Task<IActionResult> Index()
        {
            var judges = await _httpClient
                .GetFromJsonAsync<List<JudgeDto>>(JudgeApiUrl)
                ?? new List<JudgeDto>();

            judges = judges
                .OrderBy(j => j.Name)
                .ToList();

            return View(judges);
        }

        // GET: Judges/Details/{id}
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest();

            var response = await _httpClient.GetAsync(
                $"{JudgeApiUrl}/{Uri.EscapeDataString(id)}");

            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();

            response.EnsureSuccessStatusCode();

            var judge = await response.Content
                .ReadFromJsonAsync<JudgeDto>();

            if (judge == null)
                return NotFound();

            return View(judge);
        }

        // GET: Judges/Create
        public async Task<IActionResult> Create()
        {
            await LoadCourts();

            return View(new CreateJudgeDto());
        }

        // POST: Judges/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateJudgeDto judge)
        {
            if (ModelState.IsValid)
            {
                var response = await _httpClient.PostAsJsonAsync(
                    JudgeApiUrl,
                    judge);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] =
                        "Judge registered successfully.";

                    return RedirectToAction(nameof(Index));
                }

                if (response.StatusCode == HttpStatusCode.Conflict)
                {
                    ModelState.AddModelError(
                        nameof(judge.Id),
                        "This Judge ID already exists.");
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();

                    ModelState.AddModelError(
                        string.Empty,
                        string.IsNullOrWhiteSpace(error)
                            ? "Unable to create judge. Check that the selected court exists."
                            : error);
                }
            }

            await LoadCourts();

            return View(judge);
        }

        // GET: Judges/Edit/{id}
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest();

            var response = await _httpClient.GetAsync(
                $"{JudgeApiUrl}/{Uri.EscapeDataString(id)}");

            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();

            response.EnsureSuccessStatusCode();

            var judge = await response.Content
                .ReadFromJsonAsync<JudgeDto>();

            if (judge == null)
                return NotFound();

            var updateDto = new UpdateJudgeDto
            {
                Id = judge.Id,
                Name = judge.Name,
                Title = judge.Title,
                CourtId = judge.CourtId,
                Email = judge.Email,
                Phone = judge.Phone,
                AppointmentDate = judge.AppointmentDate,
                IsActive = judge.IsActive
            };

            await LoadCourts();

            return View(updateDto);
        }

        // POST: Judges/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            string id,
            UpdateJudgeDto judge)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest();

            if (id != judge.Id)
                return BadRequest();

            if (ModelState.IsValid)
            {
                var response = await _httpClient.PutAsJsonAsync(
                    $"{JudgeApiUrl}/{Uri.EscapeDataString(id)}",
                    judge);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] =
                        "Judge updated successfully.";

                    return RedirectToAction(nameof(Index));
                }

                if (response.StatusCode == HttpStatusCode.NotFound)
                    return NotFound();

                var error = await response.Content.ReadAsStringAsync();

                ModelState.AddModelError(
                    string.Empty,
                    string.IsNullOrWhiteSpace(error)
                        ? "Unable to update judge. Check the selected court."
                        : error);
            }

            await LoadCourts();

            return View(judge);
        }

        // GET: Judges/Delete/{id}
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest();

            var response = await _httpClient.GetAsync(
                $"{JudgeApiUrl}/{Uri.EscapeDataString(id)}");

            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();

            response.EnsureSuccessStatusCode();

            var judge = await response.Content
                .ReadFromJsonAsync<JudgeDto>();

            if (judge == null)
                return NotFound();

            return View(judge);
        }

        // POST: Judges/Delete/{id}
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest();

            var response = await _httpClient.DeleteAsync(
                $"{JudgeApiUrl}/{Uri.EscapeDataString(id)}");

            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();

            if (response.StatusCode == HttpStatusCode.Conflict)
            {
                TempData["Error"] =
                    "Cannot delete a judge assigned to court cases. Deactivate instead.";

                return RedirectToAction(nameof(Index));
            }

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Unable to delete judge.";

                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = "Judge deleted successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Load active courts for the Create and Edit dropdowns
        private async Task LoadCourts()
        {
            var courts = await _httpClient
                .GetFromJsonAsync<List<CourtDto>>(CourtApiUrl)
                ?? new List<CourtDto>();

            ViewBag.Courts = courts
                .Where(c => c.IsActive == true)
                .OrderBy(c => c.Name)
                .ToList();
        }
    }
}
