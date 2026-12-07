
using CourtOnlineWeek5.DTOs.ChargeDTO;
using CourtOnlineWeek5.DTOs.CourtCaseDTO;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Http.Json;

namespace CourtOnlineWeek5.Controllers
{
    public class ChargesController : Controller
    {
        private readonly HttpClient _httpClient;

        public ChargesController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("CourtOnlineAPI");
        }

        // Handles API GET requests.
        // Returns null when the API responds with 404.
        private async Task<T?> GetApiDataAsync<T>(string url)
        {
            using var response = await _httpClient.GetAsync(url);

            if (response.StatusCode == HttpStatusCode.NotFound)
                return default;

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<T>();
        }

        // GET: Charges
        // GET: Charges?courtCaseId=5
        public async Task<IActionResult> Index(int? courtCaseId)
        {
            var url = courtCaseId.HasValue
                ? $"api/Charges?courtCaseId={courtCaseId.Value}"
                : "api/Charges";

            var charges = await GetApiDataAsync<List<ChargeDto>>(url)
                ?? new List<ChargeDto>();

            if (courtCaseId.HasValue)
                ViewBag.CourtCaseId = courtCaseId.Value;

            return View(charges.OrderBy(c => c.Name).ToList());
        }

        // GET: Charges/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var charge = await GetApiDataAsync<ChargeDto>(
                $"api/Charges/{id}");

            if (charge == null)
                return NotFound();

            return View(charge);
        }

        // GET: Charges/Create?courtCaseId=5
        public async Task<IActionResult> Create(int courtCaseId)
        {
            if (courtCaseId <= 0)
                return BadRequest("Invalid court case ID.");

            var courtCase = await GetApiDataAsync<DTOs.ChargeDTO.CourtCaseDto>(
                $"api/Charges/{courtCaseId}/create");

            if (courtCase == null)
                return NotFound("Court case not found.");

            ViewBag.CourtCase = courtCase;

            var charge = new CreateChargeDto
            {
                CourtCaseId = courtCase.Id
            };

            return View(charge);
        }

        // POST: Charges/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateChargeDto charge)
        {
            var courtCase = await GetApiDataAsync<DTOs.ChargeDTO.CourtCaseDto>(
                $"api/Charges/{charge.CourtCaseId}/create");

            if (courtCase == null)
                return NotFound("Court case not found.");

            if (ModelState.IsValid)
            {
                using var response = await _httpClient.PostAsJsonAsync(
                    "api/Charges",
                    charge);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Charge added successfully.";

                    return RedirectToAction(
                        "Manage",
                        "CourtCases",
                        new { originalCaseId = courtCase.OriginalCaseId });
                }

                var error = await response.Content.ReadAsStringAsync();

                ModelState.AddModelError(
                    string.Empty,
                    string.IsNullOrWhiteSpace(error)
                        ? "The API could not create the charge."
                        : error);
            }

            ViewBag.CourtCase = courtCase;

            return View(charge);
        }

        // GET: Charges/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var charge = await GetApiDataAsync<ChargeDto>(
                $"api/Charges/{id}/edit");

            if (charge == null)
                return NotFound();

            var courtCase = await GetApiDataAsync<DTOs.ChargeDTO.CourtCaseDto>(
                $"api/Charges/{charge.CourtCaseId}/create");

            if (courtCase == null)
                return NotFound("Associated court case not found.");

            var updateDto = new UpdateChargeDto
            {
                Name = charge.Name,
                ChargeCode = charge.ChargeCode,
                Statute = charge.Statute,
                Description = charge.Description,
                Plea = charge.Plea,
                Severity = charge.Severity
            };

            ViewBag.CourtCase = courtCase;
            ViewBag.ChargeId = id;

            return View(updateDto);
        }

        // POST: Charges/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            UpdateChargeDto charge)
        {
            var existing = await GetApiDataAsync<ChargeDto>(
                $"api/Charges/{id}");

            if (existing == null)
                return NotFound();

            var courtCase = await GetApiDataAsync<DTOs.ChargeDTO.CourtCaseDto>(
                $"api/Charges/{existing.CourtCaseId}/create");

            if (courtCase == null)
                return NotFound("Associated court case not found.");

            if (ModelState.IsValid)
            {
                using var response = await _httpClient.PutAsJsonAsync(
                    $"api/Charges/{id}",
                    charge);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Charge updated successfully.";

                    return RedirectToAction(
                        "Manage",
                        "CourtCases",
                        new { originalCaseId = courtCase.OriginalCaseId });
                }

                var error = await response.Content.ReadAsStringAsync();

                ModelState.AddModelError(
                    string.Empty,
                    string.IsNullOrWhiteSpace(error)
                        ? "The API could not update the charge."
                        : error);
            }

            ViewBag.CourtCase = courtCase;
            ViewBag.ChargeId = id;

            return View(charge);
        }

        // GET: Charges/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var charge = await GetApiDataAsync<ChargeDto>(
                $"api/Charges/{id}/delete");

            if (charge == null)
                return NotFound();

            return View(charge);
        }

        // POST: Charges/Delete/5
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var charge = await GetApiDataAsync<ChargeDto>(
                $"api/Charges/{id}");

            if (charge == null)
                return NotFound();

            var courtCase = await GetApiDataAsync<DTOs.ChargeDTO.CourtCaseDto>(
                $"api/Charges/{charge.CourtCaseId}/create");

            if (courtCase == null)
                return NotFound("Associated court case not found.");

            using var response = await _httpClient.DeleteAsync(
                $"api/Charges/{id}");

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "The charge could not be deleted.";

                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = "Charge deleted successfully.";

            return RedirectToAction(
                "Manage",
                "CourtCases",
                new { originalCaseId = courtCase.OriginalCaseId });
        }
    }
}
