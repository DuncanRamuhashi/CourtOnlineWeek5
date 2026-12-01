
using CourtOnlineWeek5.Generic;
using CourtOnlineWeek5.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Http.Json;

namespace CourtOnlineWeek5.Controllers
{
    public class CourtCasesController : Controller
    {
        private readonly HttpClient _httpClient;

        public CourtCasesController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("CourtOnlineAPI");
        }

        // GET: CourtCases
        public async Task<IActionResult> Index()
        {
            return await ErrorHandler.ExecuteAsync(async () =>
            {
                var response = await _httpClient.GetAsync("api/CourtCases");

                response.EnsureSuccessStatusCode();

                var courtCases = await response.Content
                    .ReadFromJsonAsync<List<CourtCase>>()
                    ?? new List<CourtCase>();

                ViewBag.CourtCases = courtCases;

                return View();
            });
        }

        // GET: CourtCases/Manage?originalCaseId=5
        public async Task<IActionResult> Manage(int originalCaseId)
        {
            return await ErrorHandler.ExecuteAsync(async () =>
            {
                var response = await _httpClient.GetAsync(
                    $"api/CourtCases/manage/{originalCaseId}");

                if (response.StatusCode == HttpStatusCode.NotFound)
                    return NotFound();

                response.EnsureSuccessStatusCode();

                var courtCase = await response.Content
                    .ReadFromJsonAsync<CourtCase>();

                if (courtCase == null)
                    return NotFound();

                ViewBag.OriginalCase = courtCase.OriginalCase;
                ViewBag.CourtCase = courtCase;

                ViewBag.Courts = await GetApiList<Court>(
                    "api/Courts");

                ViewBag.Judges = await GetApiList<Judge>(
                    "api/Judges");

                ViewBag.Prosecutors = await GetApiList<Prosecutor>(
                    "api/Prosecutors");

                ViewBag.Charges = courtCase.Charges
                    ?? new List<Charge>();

                ViewBag.Defendants = courtCase.CourtCaseDefendants
                    ?? new List<CourtCaseDefendant>();

                return View();
            });
        }

        // GET: CourtCases/Create?originalCaseId=5
        public async Task<IActionResult> Create(int originalCaseId)
        {
            return await ErrorHandler.ExecuteAsync(async () =>
            {
                var response = await _httpClient.GetAsync(
                    $"api/CourtCases/create/{originalCaseId}");

                if (response.StatusCode == HttpStatusCode.NotFound)
                    return NotFound();

                response.EnsureSuccessStatusCode();

                var data = await response.Content
                    .ReadFromJsonAsync<CourtCaseCreateData>();

                if (data == null)
                    return NotFound();

                ViewBag.OriginalCase = data.OriginalCase;
                ViewBag.Courts = data.Courts;
                ViewBag.Judges = data.Judges;
                ViewBag.Prosecutors = data.Prosecutors;

                return View();
            });
        }

        // POST: CourtCases/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CourtCase courtCase)
        {
            return await ErrorHandler.ExecuteAsync(async () =>
            {
                if (ModelState.IsValid)
                {
                    var response = await _httpClient.PostAsJsonAsync(
                        "api/CourtCases",
                        courtCase);

                    if (response.IsSuccessStatusCode)
                    {
                        TempData["Success"] =
                            "Court case created successfully.";

                        return RedirectToAction(
                            nameof(Manage),
                            new { originalCaseId = courtCase.OriginalCaseId });
                    }

                    if (response.StatusCode == HttpStatusCode.Conflict)
                    {
                        ModelState.AddModelError(
                            string.Empty,
                            "A court case already exists or the selected records are invalid.");
                    }
                    else
                    {
                        ModelState.AddModelError(
                            string.Empty,
                            "The API could not create the court case.");
                    }
                }

                var dataResponse = await _httpClient.GetAsync(
                    $"api/CourtCases/create/{courtCase.OriginalCaseId}");

                if (dataResponse.IsSuccessStatusCode)
                {
                    var data = await dataResponse.Content
                        .ReadFromJsonAsync<CourtCaseCreateData>();

                    ViewBag.OriginalCase = data?.OriginalCase;
                    ViewBag.Courts = data?.Courts;
                    ViewBag.Judges = data?.Judges;
                    ViewBag.Prosecutors = data?.Prosecutors;
                }

                return View(courtCase);
            });
        }

        // GET: CourtCases/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            return await ErrorHandler.ExecuteAsync(async () =>
            {
                var response = await _httpClient.GetAsync(
                    $"api/CourtCases/{id}/edit");

                if (response.StatusCode == HttpStatusCode.NotFound)
                    return NotFound();

                response.EnsureSuccessStatusCode();

                var courtCase = await response.Content
                    .ReadFromJsonAsync<CourtCase>();

                if (courtCase == null)
                    return NotFound();

                await LoadEditDropdowns();

                ViewBag.OriginalCaseId = courtCase.OriginalCaseId;

                return View(courtCase);
            });
        }

        // POST: CourtCases/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CourtCase courtCase)
        {
            return await ErrorHandler.ExecuteAsync(async () =>
            {
                if (id != courtCase.Id)
                    return BadRequest();

                ModelState.Remove(nameof(CourtCase.Court));
                ModelState.Remove(nameof(CourtCase.Judge));
                ModelState.Remove(nameof(CourtCase.Prosecutor));
                ModelState.Remove(nameof(CourtCase.OriginalCase));

                if (ModelState.IsValid)
                {
                    var updateData = new
                    {
                        courtCase.Status,
                        courtCase.CourtId,
                        courtCase.JudgeId,
                        courtCase.ProsecutorId,
                        courtCase.CaseNumber,
                        courtCase.FilingDate,
                        courtCase.NextHearingDate,
                        courtCase.ClosedDate,
                        courtCase.Outcome,
                        courtCase.Notes,
                        courtCase.IsConfidential
                    };

                    var response = await _httpClient.PutAsJsonAsync(
                        $"api/CourtCases/{id}",
                        updateData);

                    if (response.IsSuccessStatusCode)
                    {
                        TempData["Success"] =
                            "Court case updated successfully.";

                        return RedirectToAction(
                            nameof(Manage),
                            new { originalCaseId = courtCase.OriginalCaseId });
                    }

                    ModelState.AddModelError(
                        string.Empty,
                        "The API could not update the court case. Check your selected court, judge and prosecutor.");
                }

                await LoadEditDropdowns();

                ViewBag.OriginalCaseId = courtCase.OriginalCaseId;

                return View(courtCase);
            });
        }

        // GET: CourtCases/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            return await ErrorHandler.ExecuteAsync(async () =>
            {
                var response = await _httpClient.GetAsync(
                    $"api/CourtCases/{id}/delete");

                if (response.StatusCode == HttpStatusCode.NotFound)
                    return NotFound();

                response.EnsureSuccessStatusCode();

                var courtCase = await response.Content
                    .ReadFromJsonAsync<CourtCase>();

                if (courtCase == null)
                    return NotFound();

                ViewBag.CourtCase = courtCase;

                return View();
            });
        }

        // POST: CourtCases/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            return await ErrorHandler.ExecuteAsync(async () =>
            {
                var getResponse = await _httpClient.GetAsync(
                    $"api/CourtCases/{id}/edit");

                if (getResponse.StatusCode == HttpStatusCode.NotFound)
                    return NotFound();

                getResponse.EnsureSuccessStatusCode();

                var courtCase = await getResponse.Content
                    .ReadFromJsonAsync<CourtCase>();

                if (courtCase == null)
                    return NotFound();

                var response = await _httpClient.DeleteAsync(
                    $"api/CourtCases/{id}");

                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] =
                        "Court case could not be deleted.";

                    return RedirectToAction(
                        nameof(Manage),
                        new { originalCaseId = courtCase.OriginalCaseId });
                }

                TempData["Success"] =
                    "Court case deleted successfully.";

                return RedirectToAction(
                    nameof(Manage),
                    new { originalCaseId = courtCase.OriginalCaseId });
            });
        }

        // GET: CourtCases/AddDefendant?courtCaseId=5
        public async Task<IActionResult> AddDefendant(int courtCaseId)
        {
            return await ErrorHandler.ExecuteAsync(async () =>
            {
                var caseResponse = await _httpClient.GetAsync(
                    $"api/CourtCases/{courtCaseId}/edit");

                if (caseResponse.StatusCode == HttpStatusCode.NotFound)
                    return NotFound();

                caseResponse.EnsureSuccessStatusCode();

                var courtCase = await caseResponse.Content
                    .ReadFromJsonAsync<CourtCase>();

                if (courtCase == null)
                    return NotFound();

                var response = await _httpClient.GetAsync(
                    $"api/CourtCases/{courtCaseId}/defendants/available");

                response.EnsureSuccessStatusCode();

                var defendants = await response.Content
                    .ReadFromJsonAsync<List<Defendant>>()
                    ?? new List<Defendant>();

                ViewBag.AvailableDefendants = defendants;
                ViewBag.CourtCaseId = courtCaseId;
                ViewBag.OriginalCaseId = courtCase.OriginalCaseId;

                return View();
            });
        }

        // POST: CourtCases/AddDefendant
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddDefendant(
            int courtCaseId,
            string defendantId,
            string role,
            bool isPrimary)
        {
            return await ErrorHandler.ExecuteAsync(async () =>
            {
                var requestData = new
                {
                    CourtCaseId = courtCaseId,
                    DefendantId = defendantId,
                    Role = string.IsNullOrWhiteSpace(role)
                        ? "Accused"
                        : role,
                    IsPrimary = isPrimary
                };

                var response = await _httpClient.PostAsJsonAsync(
                    "api/CourtCases/defendants",
                    requestData);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] =
                        "Defendant added to court case successfully.";

                    var caseResponse = await _httpClient.GetAsync(
                        $"api/CourtCases/{courtCaseId}/edit");

                    caseResponse.EnsureSuccessStatusCode();

                    var courtCase = await caseResponse.Content
                        .ReadFromJsonAsync<CourtCase>();

                    return RedirectToAction(
                        nameof(Manage),
                        new { originalCaseId = courtCase!.OriginalCaseId });
                }

                TempData["Error"] =
                    "The defendant could not be added. They may already be assigned to this case.";

                return RedirectToAction(
                    nameof(AddDefendant),
                    new { courtCaseId });
            });
        }

        // POST: CourtCases/RemoveDefendant
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveDefendant(
            int courtCaseId,
            string defendantId)
        {
            return await ErrorHandler.ExecuteAsync(async () =>
            {
                var requestData = new
                {
                    CourtCaseId = courtCaseId,
                    DefendantId = defendantId
                };

                var request = new HttpRequestMessage(
                    HttpMethod.Delete,
                    "api/CourtCases/defendants")
                {
                    Content = JsonContent.Create(requestData)
                };

                var response = await _httpClient.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] =
                        "Defendant could not be removed.";

                    return RedirectToAction(nameof(Index));
                }

                var caseResponse = await _httpClient.GetAsync(
                    $"api/CourtCases/{courtCaseId}/edit");

                caseResponse.EnsureSuccessStatusCode();

                var courtCase = await caseResponse.Content
                    .ReadFromJsonAsync<CourtCase>();

                if (courtCase == null)
                    return NotFound();

                TempData["Success"] =
                    "Defendant removed from court case successfully.";

                return RedirectToAction(
                    nameof(Manage),
                    new { originalCaseId = courtCase.OriginalCaseId });
            });
        }

        // Load dropdowns from the API
        private async Task LoadEditDropdowns()
        {
            ViewBag.Courts = await GetApiList<Court>("api/Courts");

            ViewBag.Judges = await GetApiList<Judge>("api/Judges");

            ViewBag.Prosecutors = await GetApiList<Prosecutor>(
                "api/Prosecutors");
        }

        // Reusable API GET for dropdown lists
        private async Task<List<T>> GetApiList<T>(string url)
        {
            var response = await _httpClient.GetAsync(url);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<T>>()
                ?? new List<T>();
        }

        // API create response
        private class CourtCaseCreateData
        {
            public OriginalCase? OriginalCase { get; set; }

            public List<Court>? Courts { get; set; }

            public List<Judge>? Judges { get; set; }

            public List<Prosecutor>? Prosecutors { get; set; }
        }
    }
}
