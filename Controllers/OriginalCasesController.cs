
using CourtOnlineWeek5.DTOs.OriginalCaseDTO;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;

namespace CourtOnlineWeek5.Controllers
{
    public class OriginalCasesController : Controller
    {
        private HttpClient API =>
            HttpContext.RequestServices
                .GetRequiredService<IHttpClientFactory>()
                .CreateClient("CourtOnlineAPI");

        private const string ApiUrl = "api/OriginalCase";

        // GET: OriginalCases
        public async Task<IActionResult> Index()
        {
            var originalCases =
                await API.GetFromJsonAsync<List<OriginalCaseDto>>(ApiUrl);

            originalCases = originalCases?
                .OrderByDescending(c => c.Date)
                .ToList() ?? new List<OriginalCaseDto>();

            return View(originalCases);
        }

        // GET: OriginalCases/Details/5
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
                return BadRequest();

            var response = await API.GetAsync($"{ApiUrl}/{id}");

            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();

            response.EnsureSuccessStatusCode();

            var originalCase = await response.Content
                .ReadFromJsonAsync<OriginalCaseDto>();

            if (originalCase == null)
                return NotFound();

            return View(originalCase);
        }

        // GET: OriginalCases/Create
        public IActionResult Create()
        {
            return View(new CreateOriginalCaseDto());
        }

        // POST: OriginalCases/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            CreateOriginalCaseDto originalCase)
        {
            if (!ModelState.IsValid)
                return View(originalCase);

            var response = await API.PostAsJsonAsync(
                ApiUrl,
                originalCase);

            if (response.StatusCode == HttpStatusCode.Conflict)
            {
                ModelState.AddModelError(
                    "CaseNumber",
                    "This case number already exists.");

                return View(originalCase);
            }

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();

                ModelState.AddModelError(
                    string.Empty,
                    string.IsNullOrWhiteSpace(error)
                        ? "Unable to register original case."
                        : error);

                return View(originalCase);
            }

            TempData["Success"] =
                "Original case registered successfully.";

            return RedirectToAction(nameof(Index));
        }

        // GET: OriginalCases/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0)
                return BadRequest();

            var response = await API.GetAsync($"{ApiUrl}/{id}");

            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();

            response.EnsureSuccessStatusCode();

            var originalCase = await response.Content
                .ReadFromJsonAsync<OriginalCaseDto>();

            if (originalCase == null)
                return NotFound();

            var updateDto = new UpdateOriginalCaseDto
            {
                CaseNumber = originalCase.CaseNumber,
                Name = originalCase.Name,
                Date = originalCase.Date,
                Description = originalCase.Description,
                CaseType = originalCase.CaseType,
                Priority = originalCase.Priority,
                ReportedBy = originalCase.ReportedBy
            };

            return View(updateDto);
        }

        // POST: OriginalCases/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            UpdateOriginalCaseDto originalCase)
        {
            if (id <= 0)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(originalCase);

            var response = await API.PutAsJsonAsync(
                $"{ApiUrl}/{id}",
                originalCase);

            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();

            if (response.StatusCode == HttpStatusCode.Conflict)
            {
                ModelState.AddModelError(
                    "CaseNumber",
                    "This case number already exists.");

                return View(originalCase);
            }

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();

                ModelState.AddModelError(
                    string.Empty,
                    string.IsNullOrWhiteSpace(error)
                        ? "Unable to update original case."
                        : error);

                return View(originalCase);
            }

            TempData["Success"] =
                "Original case updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // GET: OriginalCases/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest();

            var response = await API.GetAsync($"{ApiUrl}/{id}");

            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();

            response.EnsureSuccessStatusCode();

            var originalCase = await response.Content
                .ReadFromJsonAsync<OriginalCaseDto>();

            if (originalCase == null)
                return NotFound();

            return View(originalCase);
        }

        // POST: OriginalCases/Delete/5
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (id <= 0)
                return BadRequest();

            var response = await API.DeleteAsync(
                $"{ApiUrl}/{id}");

            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();

            if (response.StatusCode == HttpStatusCode.Conflict)
            {
                TempData["Error"] =
                    "Cannot delete an original case that has associated court cases.";

                return RedirectToAction(nameof(Index));
            }

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] =
                    "Unable to delete original case.";

                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] =
                "Original case deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}
