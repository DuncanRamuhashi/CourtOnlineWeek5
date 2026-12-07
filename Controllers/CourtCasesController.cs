
using CourtOnlineWeek5.DTOs.ChargeDTO;
using CourtOnlineWeek5.DTOs.CourtCaseDTO;
using CourtOnlineWeek5.DTOs.CourtDTO;
using CourtOnlineWeek5.DTOs.DefetendantDTO;
using CourtOnlineWeek5.DTOs.JudgeDTO;
using CourtOnlineWeek5.DTOs.ProsecutorDTO;

using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Http.Json;
using CourtCaseDto = CourtOnlineWeek5.DTOs.CourtCaseDTO.CourtCaseDto;
using CourtDto = CourtOnlineWeek5.DTOs.CourtCaseDTO.CourtDto;

namespace CourtOnlineWeek5.Controllers
{
    public class CourtCasesController : Controller
    {
        private readonly HttpClient _httpClient;

        public CourtCasesController(IHttpClientFactory httpClientFactory)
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

        // Reusable API GET method for lists.
        private async Task<List<T>> GetApiList<T>(string url)
        {
            return await GetApiDataAsync<List<T>>(url)
                ?? new List<T>();
        }

        // GET: CourtCases
        // GET: api/CourtCases
        public async Task<IActionResult> Index()
        {
            var courtCases = await GetApiList<CourtCaseDto>(
                "api/CourtCases");

            return View(courtCases);
        }

        // GET: CourtCases/Manage?originalCaseId=5
        // GET: api/CourtCases/manage/5
        public async Task<IActionResult> Manage(int originalCaseId)
        {
            if (originalCaseId <= 0)
                return BadRequest("Invalid original case ID.");

            var courtCase = await GetApiDataAsync<CourtCaseDto>(
                $"api/CourtCases/manage/{originalCaseId}");

            if (courtCase == null)
                return NotFound();

            ViewBag.OriginalCase = courtCase.OriginalCase;
            ViewBag.CourtCase = courtCase;

            ViewBag.Courts = await GetApiList<CourtDto>(
                "api/Courts");

            ViewBag.Judges = await GetApiList<JudgeDto>(
                "api/JudgeService");

            ViewBag.Prosecutors = await GetApiList<ProsecutorDto>(
                "api/ProsecutorService");

            ViewBag.Charges = courtCase.Charges;

            ViewBag.Defendants = courtCase.CourtCaseDefendants
                ?? new List<CourtCaseDefendantDto>();

            return View();
        }

        // GET: CourtCases/Create?originalCaseId=5
        // GET: api/CourtCases/create/5
        public async Task<IActionResult> Create(int originalCaseId)
        {
            if (originalCaseId <= 0)
                return BadRequest("Invalid original case ID.");

            var data = await GetApiDataAsync<CourtCaseCreateDataDto>(
                $"api/CourtCases/create/{originalCaseId}");

            if (data == null)
                return NotFound();

            ViewBag.OriginalCase = data.OriginalCase;
            ViewBag.Courts = data.Courts;
            ViewBag.Judges = data.Judges;
            ViewBag.Prosecutors = data.Prosecutors;

            return View(new CreateCourtCaseDto
            {
                OriginalCaseId = originalCaseId
            });
        }

        // POST: CourtCases/Create
        // POST: api/CourtCases
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            CreateCourtCaseDto courtCase)
        {
            if (ModelState.IsValid)
            {
                using var response = await _httpClient.PostAsJsonAsync(
                    "api/CourtCases",
                    courtCase);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] =
                        "Court case created successfully.";

                    return RedirectToAction(
                        nameof(Manage),
                        new
                        {
                            originalCaseId = courtCase.OriginalCaseId
                        });
                }

                if (response.StatusCode == HttpStatusCode.Conflict)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "A court case already exists or the selected records are invalid.");
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();

                    ModelState.AddModelError(
                        string.Empty,
                        string.IsNullOrWhiteSpace(error)
                            ? "The API could not create the court case."
                            : error);
                }
            }

            await LoadCreateDropdowns(courtCase.OriginalCaseId);

            return View(courtCase);
        }

        // GET: CourtCases/Edit/5
        // GET: api/CourtCases/5/edit
        public async Task<IActionResult> Edit(int id)
        {
            var courtCase = await GetApiDataAsync<CourtCaseDto>(
                $"api/CourtCases/{id}/edit");

            if (courtCase == null)
                return NotFound();

            var updateDto = new UpdateCourtCaseDto
            {
                CourtId = courtCase.CourtId,
                JudgeId = courtCase.JudgeId,
                ProsecutorId = courtCase.ProsecutorId,
                CaseNumber = courtCase.CaseNumber,
                FilingDate = courtCase.FilingDate,
                NextHearingDate = courtCase.NextHearingDate,
                ClosedDate = courtCase.ClosedDate,
                Outcome = courtCase.Outcome,
                Notes = courtCase.Notes,
                IsConfidential = courtCase.IsConfidential
            };

            await LoadEditDropdowns();

            ViewBag.OriginalCaseId = courtCase.OriginalCaseId;
            ViewBag.CourtCaseId = id;

            return View(updateDto);
        }

        // POST: CourtCases/Edit/5
        // PUT: api/CourtCases/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            UpdateCourtCaseDto courtCase)
        {
            if (ModelState.IsValid)
            {
                using var response = await _httpClient.PutAsJsonAsync(
                    $"api/CourtCases/{id}",
                    courtCase);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] =
                        "Court case updated successfully.";

                    var existing = await GetApiDataAsync<CourtCaseDto>(
                        $"api/CourtCases/{id}/edit");

                    if (existing == null)
                        return RedirectToAction(nameof(Index));

                    return RedirectToAction(
                        nameof(Manage),
                        new
                        {
                            originalCaseId = existing.OriginalCaseId
                        });
                }

                var error = await response.Content.ReadAsStringAsync();

                ModelState.AddModelError(
                    string.Empty,
                    string.IsNullOrWhiteSpace(error)
                        ? "The API could not update the court case. Check your selected court, judge and prosecutor."
                        : error);
            }

            await LoadEditDropdowns();

            ViewBag.CourtCaseId = id;

            return View(courtCase);
        }

        // GET: CourtCases/Delete/5
        // GET: api/CourtCases/5/delete
        public async Task<IActionResult> Delete(int id)
        {
            var courtCase = await GetApiDataAsync<CourtCaseDto>(
                $"api/CourtCases/{id}/delete");

            if (courtCase == null)
                return NotFound();

            ViewBag.CourtCase = courtCase;

            return View();
        }

        // POST: CourtCases/Delete/5
        // DELETE: api/CourtCases/5
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var courtCase = await GetApiDataAsync<CourtCaseDto>(
                $"api/CourtCases/{id}/edit");

            if (courtCase == null)
                return NotFound();

            using var response = await _httpClient.DeleteAsync(
                $"api/CourtCases/{id}");

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] =
                    "Court case could not be deleted.";

                return RedirectToAction(
                    nameof(Manage),
                    new
                    {
                        originalCaseId = courtCase.OriginalCaseId
                    });
            }

            TempData["Success"] =
                "Court case deleted successfully.";

            return RedirectToAction(
                nameof(Manage),
                new
                {
                    originalCaseId = courtCase.OriginalCaseId
                });
        }

        // GET: CourtCases/AddDefendant?courtCaseId=5
        // GET: api/CourtCases/5/defendants/available
        public async Task<IActionResult> AddDefendant(int courtCaseId)
        {
            var courtCase = await GetApiDataAsync<CourtCaseDto>(
                $"api/CourtCases/{courtCaseId}/edit");

            if (courtCase == null)
                return NotFound();

            var defendants = await GetApiList<DefendantDto>(
                $"api/CourtCases/{courtCaseId}/defendants/available");

            ViewBag.AvailableDefendants = defendants;
            ViewBag.CourtCaseId = courtCaseId;
            ViewBag.OriginalCaseId = courtCase.OriginalCaseId;

            return View();
        }

        // POST: CourtCases/AddDefendant
        // POST: api/CourtCases/defendants
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddDefendant(
            AddCourtCaseDefendantDto defendant)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] =
                    "Please provide valid defendant information.";

                return RedirectToAction(
                    nameof(AddDefendant),
                    new { courtCaseId = defendant.CourtCaseId });
            }

            using var response = await _httpClient.PostAsJsonAsync(
                "api/CourtCases/defendants",
                defendant);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] =
                    "Defendant added to court case successfully.";

                var courtCase = await GetApiDataAsync<CourtCaseDto>(
                    $"api/CourtCases/{defendant.CourtCaseId}/edit");

                if (courtCase == null)
                    return RedirectToAction(nameof(Index));

                return RedirectToAction(
                    nameof(Manage),
                    new
                    {
                        originalCaseId = courtCase.OriginalCaseId
                    });
            }

            TempData["Error"] =
                "The defendant could not be added. They may already be assigned to this case.";

            return RedirectToAction(
                nameof(AddDefendant),
                new
                {
                    courtCaseId = defendant.CourtCaseId
                });
        }

        // POST: CourtCases/RemoveDefendant
        // DELETE: api/CourtCases/defendants
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveDefendant(
            RemoveCourtCaseDefendantDto defendant)
        {
            var request = new HttpRequestMessage(
                HttpMethod.Delete,
                "api/CourtCases/defendants")
            {
                Content = JsonContent.Create(defendant)
            };

            using var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] =
                    "Defendant could not be removed.";

                return RedirectToAction(nameof(Index));
            }

            var courtCase = await GetApiDataAsync<CourtCaseDto>(
                $"api/CourtCases/{defendant.CourtCaseId}/edit");

            if (courtCase == null)
                return NotFound();

            TempData["Success"] =
                "Defendant removed from court case successfully.";

            return RedirectToAction(
                nameof(Manage),
                new
                {
                    originalCaseId = courtCase.OriginalCaseId
                });
        }

        // Load dropdowns from API.
        private async Task LoadEditDropdowns()
        {
            ViewBag.Courts = await GetApiList<CourtDto>(
                "api/Courts");

            ViewBag.Judges = await GetApiList<JudgeDto>(
                "api/JudgeService");

            ViewBag.Prosecutors = await GetApiList<ProsecutorDto>(
                "api/ProsecutorService");
        }

        // Load create dropdowns and original case.
        private async Task LoadCreateDropdowns(int originalCaseId)
        {
            var data = await GetApiDataAsync<CourtCaseCreateDataDto>(
                $"api/CourtCases/create/{originalCaseId}");

            ViewBag.OriginalCase = data?.OriginalCase;
            ViewBag.Courts = data?.Courts;
            ViewBag.Judges = data?.Judges;
            ViewBag.Prosecutors = data?.Prosecutors;
        }
    }
}
