
using CourtOnlineWeek5.DTOs.ProsecutorDTO;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;

namespace CourtOnlineWeek5.Controllers
{
    public class ProsecutorsController : Controller
    {
        private HttpClient API =>
            HttpContext.RequestServices
                .GetRequiredService<IHttpClientFactory>()
                .CreateClient("CourtOnlineAPI");

        private const string ApiUrl = "api/ProsecutorService";

        // GET: Prosecutors
        public async Task<IActionResult> Index()
        {
            var prosecutors =
                await API.GetFromJsonAsync<List<ProsecutorDto>>(ApiUrl);

            prosecutors = prosecutors?
                .OrderBy(p => p.Name)
                .ToList() ?? new List<ProsecutorDto>();

            return View(prosecutors);
        }

        // GET: Prosecutors/Details/{id}
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest();

            var response = await API.GetAsync(
                $"{ApiUrl}/{Uri.EscapeDataString(id)}");

            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();

            response.EnsureSuccessStatusCode();

            var prosecutor = await response.Content
                .ReadFromJsonAsync<ProsecutorDto>();

            if (prosecutor == null)
                return NotFound();

            return View(prosecutor);
        }

        // GET: Prosecutors/Create
        public IActionResult Create()
        {
            return View(new CreateProsecutorDto());
        }

        // POST: Prosecutors/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            CreateProsecutorDto prosecutor)
        {
            if (!ModelState.IsValid)
                return View(prosecutor);

            var response = await API.PostAsJsonAsync(
                ApiUrl,
                prosecutor);

            if (response.StatusCode == HttpStatusCode.Conflict)
            {
                ModelState.AddModelError(
                    "Id",
                    "This Prosecutor ID already exists.");

                return View(prosecutor);
            }

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();

                ModelState.AddModelError(
                    string.Empty,
                    string.IsNullOrWhiteSpace(error)
                        ? "Unable to register prosecutor."
                        : error);

                return View(prosecutor);
            }

            TempData["Success"] =
                "Prosecutor registered successfully.";

            return RedirectToAction(nameof(Index));
        }

        // GET: Prosecutors/Edit/{id}
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest();

            var response = await API.GetAsync(
                $"{ApiUrl}/{Uri.EscapeDataString(id)}");

            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();

            response.EnsureSuccessStatusCode();

            var prosecutor = await response.Content
                .ReadFromJsonAsync<ProsecutorDto>();

            if (prosecutor == null)
                return NotFound();

            var updateDto = new UpdateProsecutorDto
            {
                Id = prosecutor.Id,
                Name = prosecutor.Name,
                Rank = prosecutor.Rank,
                Office = prosecutor.Office,
                Email = prosecutor.Email,
                Phone = prosecutor.Phone,
                IsActive = prosecutor.IsActive
            };

            return View(updateDto);
        }

        // POST: Prosecutors/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            string id,
            UpdateProsecutorDto prosecutor)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest();

            if (id != prosecutor.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(prosecutor);

            var response = await API.PutAsJsonAsync(
                $"{ApiUrl}/{Uri.EscapeDataString(id)}",
                prosecutor);

            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();

                ModelState.AddModelError(
                    string.Empty,
                    string.IsNullOrWhiteSpace(error)
                        ? "Unable to update prosecutor."
                        : error);

                return View(prosecutor);
            }

            TempData["Success"] =
                "Prosecutor updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // GET: Prosecutors/Delete/{id}
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest();

            var response = await API.GetAsync(
                $"{ApiUrl}/{Uri.EscapeDataString(id)}");

            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();

            response.EnsureSuccessStatusCode();

            var prosecutor = await response.Content
                .ReadFromJsonAsync<ProsecutorDto>();

            if (prosecutor == null)
                return NotFound();

            return View(prosecutor);
        }

        // POST: Prosecutors/Delete/{id}
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest();

            var response = await API.DeleteAsync(
                $"{ApiUrl}/{Uri.EscapeDataString(id)}");

            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();

            if (response.StatusCode == HttpStatusCode.Conflict)
            {
                TempData["Error"] =
                    "Cannot delete a prosecutor assigned to court cases. Deactivate instead.";

                return RedirectToAction(nameof(Index));
            }

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] =
                    "Unable to delete prosecutor.";

                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] =
                "Prosecutor deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}
