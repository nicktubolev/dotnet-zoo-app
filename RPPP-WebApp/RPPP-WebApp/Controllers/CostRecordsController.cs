using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RPPP_WebApp.Models;

namespace RPPP_WebApp.Controllers;

public class CostRecordsController : Controller
{
    private readonly ZooDbContext _context;

    public CostRecordsController(ZooDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int page = 1, int pageSize = 10, string sort = "RecordedAt", string sortDirection = "desc")
    {
        try
        {
            var query = _context.CostRecords
                .Include(cr => cr.RelatedAnimal)
                .Include(cr => cr.RelatedEnclosure)
                .Include(cr => cr.RelatedTask)
                .AsQueryable();

            if (sortDirection == "desc")
            {
                query = sort switch
                {
                    "RelatedType" => query.OrderByDescending(cr => cr.RelatedType),
                    "Amount" => query.OrderByDescending(cr => cr.Amount),
                    "RecordedAt" => query.OrderByDescending(cr => cr.RecordedAt),
                    _ => query.OrderByDescending(cr => cr.RecordedAt)
                };
            }
            else
            {
                query = sort switch
                {
                    "RelatedType" => query.OrderBy(cr => cr.RelatedType),
                    "Amount" => query.OrderBy(cr => cr.Amount),
                    "RecordedAt" => query.OrderBy(cr => cr.RecordedAt),
                    _ => query.OrderBy(cr => cr.RecordedAt)
                };
            }

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var costRecords = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.PageSize = pageSize;
            ViewBag.Sort = sort;
            ViewBag.SortDirection = sortDirection;
            ViewBag.TotalCount = totalCount;

            return View(costRecords);
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error loading cost records: {ex.Message}";
            return View(new List<CostRecord>());
        }
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.Animals = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Animals.OrderBy(a => a.Nickname ?? a.SerialNumber).ToListAsync(), "AnimalId", "Nickname");
        ViewBag.Enclosures = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Enclosures.OrderBy(e => e.Name).ToListAsync(), "EnclosureId", "Name");
        ViewBag.Tasks = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Tasks.OrderBy(t => t.Title).ToListAsync(), "TaskId", "Title");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("RelatedType,RelatedAnimalId,RelatedEnclosureId,RelatedTaskId,Description,Amount,RecordedAt")] CostRecord costRecord)
    {
        try
        {
            if (ModelState.IsValid)
            {
                if (costRecord.RelatedType == "Animal" && costRecord.RelatedAnimalId == null)
                {
                    ModelState.AddModelError("RelatedAnimalId", "Animal must be selected when Related Type is Animal.");
                }
                else if (costRecord.RelatedType == "Enclosure" && costRecord.RelatedEnclosureId == null)
                {
                    ModelState.AddModelError("RelatedEnclosureId", "Enclosure must be selected when Related Type is Enclosure.");
                }
                else if (costRecord.RelatedType == "Task" && costRecord.RelatedTaskId == null)
                {
                    ModelState.AddModelError("RelatedTaskId", "Task must be selected when Related Type is Task.");
                }

                if (ModelState.IsValid)
                {
                    _context.Add(costRecord);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Cost record created successfully.";
                    return RedirectToAction(nameof(Index));
                }
            }
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error creating cost record: {ex.Message}";
        }

        ViewBag.Animals = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Animals.OrderBy(a => a.Nickname ?? a.SerialNumber).ToListAsync(), "AnimalId", "Nickname");
        ViewBag.Enclosures = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Enclosures.OrderBy(e => e.Name).ToListAsync(), "EnclosureId", "Name");
        ViewBag.Tasks = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Tasks.OrderBy(t => t.Title).ToListAsync(), "TaskId", "Title");
        return View(costRecord);
    }

    public async Task<IActionResult> Edit(int? id, int? page)
    {
        if (id == null)
        {
            return NotFound();
        }

        try
        {
            var costRecord = await _context.CostRecords.FindAsync(id);
            if (costRecord == null)
            {
                return NotFound();
            }

            ViewBag.Animals = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Animals.OrderBy(a => a.Nickname ?? a.SerialNumber).ToListAsync(), "([A-Za-z]*)Id", "Name");
            ViewBag.Enclosures = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Enclosures.OrderBy(e => e.Name).ToListAsync(), "([A-Za-z]*)Id", "Name");
            ViewBag.Tasks = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Tasks.OrderBy(t => t.Title).ToListAsync(), "([A-Za-z]*)Id", "Name");
            ViewBag.Page = page;
            return View(costRecord);
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error loading cost record: {ex.Message}";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("CostId,RelatedType,RelatedAnimalId,RelatedEnclosureId,RelatedTaskId,Description,Amount,RecordedAt")] CostRecord costRecord, int? page)
    {
        if (id != costRecord.CostId)
        {
            return NotFound();
        }

        try
        {
            if (ModelState.IsValid)
            {
                if (costRecord.RelatedType == "Animal" && costRecord.RelatedAnimalId == null)
                {
                    ModelState.AddModelError("RelatedAnimalId", "Animal must be selected when Related Type is Animal.");
                }
                else if (costRecord.RelatedType == "Enclosure" && costRecord.RelatedEnclosureId == null)
                {
                    ModelState.AddModelError("RelatedEnclosureId", "Enclosure must be selected when Related Type is Enclosure.");
                }
                else if (costRecord.RelatedType == "Task" && costRecord.RelatedTaskId == null)
                {
                    ModelState.AddModelError("RelatedTaskId", "Task must be selected when Related Type is Task.");
                }

                if (ModelState.IsValid)
                {
                    try
                    {
                        _context.Update(costRecord);
                        await _context.SaveChangesAsync();
                        TempData["SuccessMessage"] = "Cost record updated successfully.";
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        if (!CostRecordExists(costRecord.CostId))
                        {
                            return NotFound();
                        }
                        throw;
                    }

                    if (page.HasValue)
                    {
                        return RedirectToAction(nameof(Index), new { page = page.Value });
                    }
                    return RedirectToAction(nameof(Index));
                }
            }
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error updating cost record: {ex.Message}";
        }

        ViewBag.Animals = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Animals.OrderBy(a => a.Nickname ?? a.SerialNumber).ToListAsync(), "AnimalId", "Nickname");
        ViewBag.Enclosures = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Enclosures.OrderBy(e => e.Name).ToListAsync(), "EnclosureId", "Name");
        ViewBag.Tasks = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Tasks.OrderBy(t => t.Title).ToListAsync(), "TaskId", "Title");
        ViewBag.Page = page;
        return View(costRecord);
    }

    public async Task<IActionResult> Delete(int? id, int? page)
    {
        if (id == null)
        {
            return NotFound();
        }

        try
        {
            var costRecord = await _context.CostRecords
                .Include(cr => cr.RelatedAnimal)
                .Include(cr => cr.RelatedEnclosure)
                .Include(cr => cr.RelatedTask)
                .FirstOrDefaultAsync(m => m.CostId == id);

            if (costRecord == null)
            {
                return NotFound();
            }

            ViewBag.Page = page;
            return View(costRecord);
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error loading cost record: {ex.Message}";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, int? page)
    {
        try
        {
            var costRecord = await _context.CostRecords.FindAsync(id);
            if (costRecord != null)
            {
                _context.CostRecords.Remove(costRecord);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Cost record deleted successfully.";
            }

            if (page.HasValue)
            {
                return RedirectToAction(nameof(Index), new { page = page.Value });
            }
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error deleting cost record: {ex.Message}";
            return RedirectToAction(nameof(Index));
        }
    }

    private bool CostRecordExists(int id)
    {
        return _context.CostRecords.Any(e => e.CostId == id);
    }
}

