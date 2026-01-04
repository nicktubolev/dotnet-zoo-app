using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RPPP_WebApp.Models;

namespace RPPP_WebApp.Controllers;

public class EnclosuresController : Controller
{
    private readonly ZooDbContext _context;

    public EnclosuresController(ZooDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        try
        {
            var enclosure = await _context.Enclosures
                .Include(e => e.Location)
                .Include(e => e.Animals)
                    .ThenInclude(a => a.AnimalStatus)
                .FirstOrDefaultAsync(m => m.EnclosureId == id);

            if (enclosure == null)
            {
                return NotFound();
            }

            return View(enclosure);
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error loading enclosure: {ex.Message}";
            return RedirectToAction(nameof(Index));
        }
    }

    public async Task<IActionResult> Index(int page = 1, int pageSize = 10, string sort = "Name", string sortDirection = "asc")
    {
        try
        {
            var query = _context.Enclosures.Include(e => e.Location).AsQueryable();

            if (sortDirection == "desc")
            {
                query = sort switch
                {
                    "Name" => query.OrderByDescending(e => e.Name),
                    "Location" => query.OrderByDescending(e => e.Location != null ? e.Location.Name : ""),
                    "Type" => query.OrderByDescending(e => e.Type),
                    "AreaSqM" => query.OrderByDescending(e => e.AreaSqM),
                    _ => query.OrderByDescending(e => e.Name)
                };
            }
            else
            {
                query = sort switch
                {
                    "Name" => query.OrderBy(e => e.Name),
                    "Location" => query.OrderBy(e => e.Location != null ? e.Location.Name : ""),
                    "Type" => query.OrderBy(e => e.Type),
                    "AreaSqM" => query.OrderBy(e => e.AreaSqM),
                    _ => query.OrderBy(e => e.Name)
                };
            }

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var enclosures = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.PageSize = pageSize;
            ViewBag.Sort = sort;
            ViewBag.SortDirection = sortDirection;
            ViewBag.TotalCount = totalCount;

            return View(enclosures);
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error loading enclosures: {ex.Message}";
            return View(new List<Enclosure>());
        }
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.Locations = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Locations.OrderBy(l => l.Name).ToListAsync(), "LocationId", "Name");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,LocationId,Type,AreaSqM,Notes")] Enclosure enclosure)
    {
        try
        {
            if (ModelState.IsValid)
            {
                _context.Add(enclosure);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Enclosure created successfully.";
                return RedirectToAction(nameof(Index));
            }
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error creating enclosure: {ex.Message}";
        }

        ViewBag.Locations = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Locations.OrderBy(l => l.Name).ToListAsync(), "LocationId", "Name");
        return View(enclosure);
    }

    public async Task<IActionResult> Edit(int? id, int? page)
    {
        if (id == null)
        {
            return NotFound();
        }

        try
        {
            var enclosure = await _context.Enclosures.FindAsync(id);
            if (enclosure == null)
            {
                return NotFound();
            }

            ViewBag.Locations = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Locations.OrderBy(l => l.Name).ToListAsync(), "LocationId", "Name");
            ViewBag.Page = page;
            return View(enclosure);
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error loading enclosure: {ex.Message}";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("EnclosureId,Name,LocationId,Type,AreaSqM,Notes")] Enclosure enclosure, int? page)
    {
        if (id != enclosure.EnclosureId)
        {
            return NotFound();
        }

        try
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(enclosure);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Enclosure updated successfully.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EnclosureExists(enclosure.EnclosureId))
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
            TempData["ErrorMessage"] = $"Error updating enclosure: {ex.Message}";
        }

        ViewBag.Locations = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Locations.OrderBy(l => l.Name).ToListAsync(), "LocationId", "Name");
        ViewBag.Page = page;
        return View(enclosure);
    }

    public async Task<IActionResult> Delete(int? id, int? page)
    {
        if (id == null)
        {
            return NotFound();
        }

        try
        {
            var enclosure = await _context.Enclosures
                .Include(e => e.Location)
                .FirstOrDefaultAsync(m => m.EnclosureId == id);

            if (enclosure == null)
            {
                return NotFound();
            }

            ViewBag.Page = page;
            return View(enclosure);
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error loading enclosure: {ex.Message}";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, int? page)
    {
        try
        {
            var enclosure = await _context.Enclosures.FindAsync(id);
            if (enclosure != null)
            {
                _context.Enclosures.Remove(enclosure);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Enclosure deleted successfully.";
            }

            if (page.HasValue)
            {
                return RedirectToAction(nameof(Index), new { page = page.Value });
            }
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error deleting enclosure: {ex.Message}";
            return RedirectToAction(nameof(Index));
        }
    }

    private bool EnclosureExists(int id)
    {
        return _context.Enclosures.Any(e => e.EnclosureId == id);
    }
}

