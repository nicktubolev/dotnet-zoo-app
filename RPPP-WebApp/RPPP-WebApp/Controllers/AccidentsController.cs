using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RPPP_WebApp.Models;

namespace RPPP_WebApp.Controllers;

public class AccidentsController : Controller
{
    private readonly ZooDbContext _context;

    public AccidentsController(ZooDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int page = 1, int pageSize = 10, string sort = "DateOccurred", string sortDirection = "desc")
    {
        try
        {
            var query = _context.Accidents
                .Include(a => a.AccidentSeverity)
                .Include(a => a.Enclosure)
                .Include(a => a.ReportedByEmployee)
                .AsQueryable();

            if (sortDirection == "desc")
            {
                query = sort switch
                {
                    "DateOccurred" => query.OrderByDescending(a => a.DateOccurred),
                    "Severity" => query.OrderByDescending(a => a.AccidentSeverity != null ? a.AccidentSeverity.Name : ""),
                    "Enclosure" => query.OrderByDescending(a => a.Enclosure != null ? a.Enclosure.Name : ""),
                    "ReportedBy" => query.OrderByDescending(a => a.ReportedByEmployee != null ? a.ReportedByEmployee.LastName : ""),
                    _ => query.OrderByDescending(a => a.DateOccurred)
                };
            }
            else
            {
                query = sort switch
                {
                    "DateOccurred" => query.OrderBy(a => a.DateOccurred),
                    "Severity" => query.OrderBy(a => a.AccidentSeverity != null ? a.AccidentSeverity.Name : ""),
                    "Enclosure" => query.OrderBy(a => a.Enclosure != null ? a.Enclosure.Name : ""),
                    "ReportedBy" => query.OrderBy(a => a.ReportedByEmployee != null ? a.ReportedByEmployee.LastName : ""),
                    _ => query.OrderBy(a => a.DateOccurred)
                };
            }

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var accidents = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.PageSize = pageSize;
            ViewBag.Sort = sort;
            ViewBag.SortDirection = sortDirection;
            ViewBag.TotalCount = totalCount;

            return View(accidents);
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error loading accidents: {ex.Message}";
            return View(new List<Accident>());
        }
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.AccidentSeverities = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.AccidentSeverities.OrderBy(as_ => as_.Name).ToListAsync(), "SeverityId", "Name");
        ViewBag.Enclosures = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Enclosures.OrderBy(e => e.Name).ToListAsync(), "EnclosureId", "Name");
        ViewBag.Employees = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Employees.OrderBy(e => e.LastName).ThenBy(e => e.FirstName).ToListAsync(), "UserId", "LastName");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("DateOccurred,Description,SeverityId,EnclosureId,ReportedBy,Notes")] Accident accident)
    {
        try
        {
            if (ModelState.IsValid)
            {
                _context.Add(accident);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Accident created successfully.";
                return RedirectToAction(nameof(Index));
            }
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error creating accident: {ex.Message}";
        }

        ViewBag.AccidentSeverities = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.AccidentSeverities.OrderBy(as_ => as_.Name).ToListAsync(), "SeverityId", "Name");
        ViewBag.Enclosures = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Enclosures.OrderBy(e => e.Name).ToListAsync(), "EnclosureId", "Name");
        ViewBag.Employees = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Employees.OrderBy(e => e.LastName).ThenBy(e => e.FirstName).ToListAsync(), "UserId", "LastName");
        return View(accident);
    }

    public async Task<IActionResult> Edit(int? id, int? page)
    {
        if (id == null)
        {
            return NotFound();
        }

        try
        {
            var accident = await _context.Accidents.FindAsync(id);
            if (accident == null)
            {
                return NotFound();
            }

            ViewBag.AccidentSeverities = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.AccidentSeverities.OrderBy(as_ => as_.Name).ToListAsync(), "([A-Za-z]*)Id", "Name");
            ViewBag.Enclosures = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Enclosures.OrderBy(e => e.Name).ToListAsync(), "([A-Za-z]*)Id", "Name");
            ViewBag.Employees = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Employees.OrderBy(e => e.LastName).ThenBy(e => e.FirstName).ToListAsync(), "([A-Za-z]*)Id", "Name");
            ViewBag.Page = page;
            return View(accident);
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error loading accident: {ex.Message}";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("AccidentId,DateOccurred,Description,SeverityId,EnclosureId,ReportedBy,Notes")] Accident accident, int? page)
    {
        if (id != accident.AccidentId)
        {
            return NotFound();
        }

        try
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(accident);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Accident updated successfully.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AccidentExists(accident.AccidentId))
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
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error updating accident: {ex.Message}";
        }

        ViewBag.AccidentSeverities = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.AccidentSeverities.OrderBy(as_ => as_.Name).ToListAsync(), "SeverityId", "Name");
        ViewBag.Enclosures = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Enclosures.OrderBy(e => e.Name).ToListAsync(), "EnclosureId", "Name");
        ViewBag.Employees = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Employees.OrderBy(e => e.LastName).ThenBy(e => e.FirstName).ToListAsync(), "UserId", "LastName");
        ViewBag.Page = page;
        return View(accident);
    }

    public async Task<IActionResult> Delete(int? id, int? page)
    {
        if (id == null)
        {
            return NotFound();
        }

        try
        {
            var accident = await _context.Accidents
                .Include(a => a.AccidentSeverity)
                .Include(a => a.Enclosure)
                .Include(a => a.ReportedByEmployee)
                .FirstOrDefaultAsync(m => m.AccidentId == id);

            if (accident == null)
            {
                return NotFound();
            }

            ViewBag.Page = page;
            return View(accident);
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error loading accident: {ex.Message}";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, int? page)
    {
        try
        {
            var accident = await _context.Accidents.FindAsync(id);
            if (accident != null)
            {
                _context.Accidents.Remove(accident);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Accident deleted successfully.";
            }

            if (page.HasValue)
            {
                return RedirectToAction(nameof(Index), new { page = page.Value });
            }
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error deleting accident: {ex.Message}";
            return RedirectToAction(nameof(Index));
        }
    }

    private bool AccidentExists(int id)
    {
        return _context.Accidents.Any(e => e.AccidentId == id);
    }
}

