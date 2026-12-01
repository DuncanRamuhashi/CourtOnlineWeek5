
using CourtOnlineWeek5.DTOs.ChargeDTO;
using CourtOnlineWeek5.Generic;
using CourtOnlineWeek5.Models;
using Microsoft.AspNetCore.Mvc;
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

        // Convert API DTO into MVC model
        private Charge ConvertToCharge(ChargeDto dto)
        {
            return new Charge
            {
                Id = dto.Id,
                Name = dto.Name,
                CourtCaseId = dto.CourtCaseId,
                ChargeCode = dto.ChargeCode,
                Statute = dto.Statute,
                Description = dto.Description,
                Plea = dto.Plea,
                Severity = dto.Severity,
                CourtCase = ConvertToCourtCase(dto.CourtCase)!
            };
        }

        // Convert CourtCase DTO into MVC model
        private static CourtCase? ConvertToCourtCase(CourtCaseDto? dto)
        {
            if (dto == null)
                return null;

            return new CourtCase
            {
                Id = dto.Id,
                OriginalCaseId = dto.OriginalCaseId,
                CaseNumber = dto.CaseNumber,

                OriginalCase = dto.OriginalCase == null
                    ? new OriginalCase { Id = dto.OriginalCaseId }
                    : new OriginalCase
                    {
                        Id = dto.OriginalCase.Id,
                        Name = dto.OriginalCase.Name!
                    }
            };
        }

        // Attach CourtCase relationship
        private async Task<Charge> ConvertToChargeWithCourtCase(ChargeDto dto)
        {
            var charge = ConvertToCharge(dto);

            if (charge.CourtCase == null)
            {
                var courtCaseDto = await _httpClient
                    .GetFromJsonAsync<CourtCaseDto>(
                        $"api/Charges/{dto.CourtCaseId}/create");

                charge.CourtCase = ConvertToCourtCase(courtCaseDto)!;
            }

            return charge;
        }

        // GET: Charges
        public async Task<IActionResult> Index(int? courtCaseId)
        {
            return await ErrorHandler.ExecuteAsync(async () =>
            {
                var url = courtCaseId.HasValue
                    ? $"api/Charges?courtCaseId={courtCaseId.Value}"
                    : "api/Charges";

                var charges = await _httpClient
                    .GetFromJsonAsync<List<ChargeDto>>(url)
                    ?? new List<ChargeDto>();

                if (courtCaseId.HasValue)
                    ViewBag.CourtCaseId = courtCaseId.Value;

                var chargeModels = new List<Charge>();

                foreach (var dto in charges.OrderBy(c => c.Name))
                {
                    chargeModels.Add(
                        await ConvertToChargeWithCourtCase(dto));
                }

                return View(chargeModels);
            });
        }

        // GET: Charges/Details/5
        public async Task<IActionResult> Details(int id)
        {
            return await ErrorHandler.ExecuteAsync(async () =>
            {
                var dto = await _httpClient
                    .GetFromJsonAsync<ChargeDto>($"api/Charges/{id}");

                if (dto == null)
                    return NotFound();

                var charge = await ConvertToChargeWithCourtCase(dto);

                return View(charge);
            });
        }

        // GET: Charges/Create?courtCaseId=5
        public async Task<IActionResult> Create(int courtCaseId)
        {
            return await ErrorHandler.ExecuteAsync(async () =>
            {
                if (courtCaseId <= 0)
                    return BadRequest("Invalid court case ID.");

                var courtCaseDto = await _httpClient
                    .GetFromJsonAsync<CourtCaseDto>(
                        $"api/Charges/{courtCaseId}/create");

                var courtCase = ConvertToCourtCase(courtCaseDto);

                if (courtCase == null)
                    return NotFound("Court case not found.");

                ViewBag.CourtCase = courtCase;

                var charge = new CreateChargeDto
                {
                    CourtCaseId = courtCase.Id
                };

                return View(charge);
            });
        }

        // POST: Charges/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateChargeDto charge)
        {
            return await ErrorHandler.ExecuteAsync(async () =>
            {
                if (string.IsNullOrWhiteSpace(charge.Name))
                    ModelState.AddModelError(nameof(charge.Name),
                        "Charge name is required.");

                if (charge.CourtCaseId <= 0)
                    ModelState.AddModelError(nameof(charge.CourtCaseId),
                        "A valid court case is required.");

                var courtCaseDto = await _httpClient
                    .GetFromJsonAsync<CourtCaseDto>(
                        $"api/Charges/{charge.CourtCaseId}/create");

                var courtCase = ConvertToCourtCase(courtCaseDto);

                if (courtCase == null)
                    return NotFound("Court case not found.");

                if (ModelState.IsValid)
                {
                    var response = await _httpClient
                        .PostAsJsonAsync("api/Charges", charge);

                    if (response.IsSuccessStatusCode)
                    {
                        TempData["Success"] = "Charge added successfully.";

                        return RedirectToAction(
                            "Manage",
                            "CourtCases",
                            new
                            {
                                originalCaseId = courtCase.OriginalCaseId
                            });
                    }

                    ModelState.AddModelError(
                        string.Empty,
                        "The API could not create the charge.");
                }

                ViewBag.CourtCase = courtCase;

                return View(charge);
            });
        }

        // GET: Charges/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            return await ErrorHandler.ExecuteAsync(async () =>
            {
                var dto = await _httpClient
                    .GetFromJsonAsync<ChargeDto>(
                        $"api/Charges/{id}/edit");

                if (dto == null)
                    return NotFound();

                var charge = await ConvertToChargeWithCourtCase(dto);

                return View(charge);
            });
        }

        // POST: Charges/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Charge charge)
        {
            return await ErrorHandler.ExecuteAsync(async () =>
            {
                if (id != charge.Id)
                    return BadRequest();

                ModelState.Remove(nameof(charge.CourtCase));

                if (string.IsNullOrWhiteSpace(charge.Name))
                    ModelState.AddModelError(nameof(charge.Name),
                        "Charge name is required.");

                if (charge.Name?.Length > 200)
                    ModelState.AddModelError(nameof(charge.Name),
                        "Charge name cannot exceed 200 characters.");

                var existing = await _httpClient
                    .GetFromJsonAsync<ChargeDto>(
                        $"api/Charges/{id}");

                if (existing == null)
                    return NotFound();

                charge.CourtCaseId = existing.CourtCaseId;

                var courtCaseDto = await _httpClient
                    .GetFromJsonAsync<CourtCaseDto>(
                        $"api/Charges/{existing.CourtCaseId}/create");

                var courtCase = ConvertToCourtCase(courtCaseDto);

                if (courtCase == null)
                    return NotFound("Associated court case not found.");

                if (ModelState.IsValid)
                {
                    var updateDto = new UpdateChargeDto
                    {
                        Name = charge.Name!,
                        ChargeCode = charge.ChargeCode,
                        Statute = charge.Statute,
                        Description = charge.Description,
                        Plea = charge.Plea,
                        Severity = charge.Severity
                    };

                    var response = await _httpClient
                        .PutAsJsonAsync($"api/Charges/{id}", updateDto);

                    if (response.IsSuccessStatusCode)
                    {
                        TempData["Success"] = "Charge updated successfully.";

                        return RedirectToAction(
                            "Manage",
                            "CourtCases",
                            new
                            {
                                originalCaseId = courtCase.OriginalCaseId
                            });
                    }

                    ModelState.AddModelError(
                        string.Empty,
                        "The API could not update the charge.");
                }

                charge.CourtCase = courtCase;

                return View(charge);
            });
        }

        // GET: Charges/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            return await ErrorHandler.ExecuteAsync(async () =>
            {
                var dto = await _httpClient
                    .GetFromJsonAsync<ChargeDto>(
                        $"api/Charges/{id}/delete");

                if (dto == null)
                    return NotFound();

                var charge = await ConvertToChargeWithCourtCase(dto);

                return View(charge);
            });
        }

        // POST: Charges/Delete/5
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            return await ErrorHandler.ExecuteAsync(async () =>
            {
                var dto = await _httpClient
                    .GetFromJsonAsync<ChargeDto>(
                        $"api/Charges/{id}");

                if (dto == null)
                    return NotFound();

                var courtCaseDto = await _httpClient
                    .GetFromJsonAsync<CourtCaseDto>(
                        $"api/Charges/{dto.CourtCaseId}/create");

                var courtCase = ConvertToCourtCase(courtCaseDto);

                if (courtCase == null)
                    return NotFound("Associated court case not found.");

                var response = await _httpClient
                    .DeleteAsync($"api/Charges/{id}");

                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] = "The charge could not be deleted.";

                    return RedirectToAction(nameof(Index));
                }

                TempData["Success"] = "Charge deleted successfully.";

                return RedirectToAction(
                    "Manage",
                    "CourtCases",
                    new
                    {
                        originalCaseId = courtCase.OriginalCaseId
                    });
            });
        }
    }
}
