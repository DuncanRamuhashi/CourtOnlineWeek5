
using CourtOnlineWeek5.Data;
using CourtOnlineWeek5.Generic;
using CourtOnlineWeek5.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CourtOnlineWeek5.Controllers
{
    public class DefendantsController : Controller
    {
        private CourtCaseDatabaseContext Database =>
            HttpContext.RequestServices.GetRequiredService<CourtCaseDatabaseContext>();

        // GET: Defendants
        public async Task<IActionResult> Index()
        {
            return await ErrorHandler.ExecuteAsync(async () =>
            {
                ViewBag.Defendants = await Database.Defendants
                    .AsNoTracking()
                    .OrderBy(d => d.Name)
                    .ToListAsync();

                return View();
            });
        }

        // GET: Defendants/Details/{id}
        public async Task<IActionResult> Details(string id)
        {
            return await ErrorHandler.ExecuteAsync(async () =>
            {
                if (string.IsNullOrWhiteSpace(id))
                    return BadRequest();

                ViewBag.Defendant = await Database.Defendants
                    .AsNoTracking()
                    .Include(d => d.CourtCaseDefendants)
                        .ThenInclude(cd => cd.CourtCase)
                            .ThenInclude(cc => cc.OriginalCase)
                    .FirstOrDefaultAsync(d => d.Id == id);

                if (ViewBag.Defendant == null)
                    return NotFound();

                return View();
            });
        }

        // GET: Defendants/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Defendants/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Defendant defendant)
        {
            return await ErrorHandler.ExecuteAsync(async () =>
            {
                if (await Database.Defendants.AnyAsync(d => d.Id == defendant.Id))
                {
                    ModelState.AddModelError("Id", "This Defendant ID already exists.");
                }

                if (ModelState.IsValid)
                {
                    Database.Defendants.Add(defendant);

                    await Database.SaveChangesAsync();

                    TempData["Success"] = "Defendant registered successfully.";

                    return RedirectToAction(nameof(Index));
                }

                return View(defendant);
            });
        }

        // GET: Defendants/Edit/{id}
        public async Task<IActionResult> Edit(string id)
        {
            return await ErrorHandler.ExecuteAsync(async () =>
            {
                if (string.IsNullOrWhiteSpace(id))
                    return BadRequest();

                var defendant = await Database.Defendants.FindAsync(id);

                if (defendant == null)
                    return NotFound();

                return View(defendant);
            });
        }

        // POST: Defendants/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, Defendant defendant)
        {
            return await ErrorHandler.ExecuteAsync(async () =>
            {
                if (id != defendant.Id)
                    return BadRequest();

                if (ModelState.IsValid)
                {
                    var existing = await Database.Defendants.FindAsync(id);

                    if (existing == null)
                        return NotFound();

                    existing.Name = defendant.Name;
                    existing.Idnumber = defendant.Idnumber;
                    existing.DateOfBirth = defendant.DateOfBirth;
                    existing.Gender = defendant.Gender;
                    existing.Address = defendant.Address;
                    existing.Phone = defendant.Phone;
                    existing.Nationality = defendant.Nationality;
                    existing.IsInCustody = defendant.IsInCustody;

                    await Database.SaveChangesAsync();

                    TempData["Success"] = "Defendant updated successfully.";

                    return RedirectToAction(nameof(Index));
                }

                return View(defendant);
            });
        }

        // GET: Defendants/Delete/{id}
        public async Task<IActionResult> Delete(string id)
        {
            return await ErrorHandler.ExecuteAsync(async () =>
            {
                if (string.IsNullOrWhiteSpace(id))
                    return BadRequest();

                ViewBag.Defendant = await Database.Defendants
                    .AsNoTracking()
                    .Include(d => d.CourtCaseDefendants)
                    .FirstOrDefaultAsync(d => d.Id == id);

                if (ViewBag.Defendant == null)
                    return NotFound();

                return View();
            });
        }

        // POST: Defendants/Delete/{id}
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            return await ErrorHandler.ExecuteAsync(async () =>
            {
                var defendant = await Database.Defendants
                    .Include(d => d.CourtCaseDefendants)
                    .FirstOrDefaultAsync(d => d.Id == id);

                if (defendant == null)
                    return NotFound();

                if (defendant.CourtCaseDefendants.Any())
                {
                    TempData["Error"] =
                        "Cannot delete a defendant who is assigned to court cases. Remove assignments first.";

                    return RedirectToAction(nameof(Index));
                }

                Database.Defendants.Remove(defendant);

                await Database.SaveChangesAsync();

                TempData["Success"] = "Defendant deleted successfully.";

                return RedirectToAction(nameof(Index));
            });
        }
    }
}
