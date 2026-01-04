using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RPPP_WebApp.Models;

namespace RPPP_WebApp.Controllers;

public class LocationsController : Controller
{
    private readonly ZooDbContext _context;

    public LocationsController(ZooDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int page = 1, int pageSize = 10, string sort = "Name", string sortDirection = "asc")
    {
        try
        {
            var query = _context.Locations.Include(l => l.LocationType).AsQueryable();

            if (sortDirection == "desc")
            {
                query = sort switch
                {
                    "Name" => query.OrderByDescending(l => l.Name),
                    "Type" => query.OrderByDescending(l => l.LocationType != null ? l.LocationType.Name : ""),
                    _ => query.OrderByDescending(l => l.Name)
                };
            }
            else
            {
                query = sort switch
                {
                    "Name" => query.OrderBy(l => l.Name),
                    "Type" => query.OrderBy(l => l.LocationType != null ? l.LocationType.Name : ""),
                    _ => query.OrderBy(l => l.Name)
                };
            }

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var locations = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.PageSize = pageSize;
            ViewBag.Sort = sort;
            ViewBag.SortDirection = sortDirection;
            ViewBag.TotalCount = totalCount;

            return View(locations);
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error loading locations: {ex.Message}";
            return View(new List<Location>());
        }
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.LocationTypes = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.LocationTypes.OrderBy(lt => lt.Name).ToListAsync(), "TypeId", "Name");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("TypeId,Name,Description")] Location location)
    {
        try
        {
            if (ModelState.IsValid)
            {
                _context.Add(location);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Location created successfully.";
                return RedirectToAction(nameof(Index));
            }
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error creating location: {ex.Message}";
        }

        ViewBag.LocationTypes = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.LocationTypes.OrderBy(lt => lt.Name).ToListAsync(), "TypeId", "Name");
        return View(location);
    }

    public async Task<IActionResult> Edit(int? id, int? page)
    {
        if (id == null)
        {
            return NotFound();
        }

        try
        {
            var location = await _context.Locations.FindAsync(id);
            if (location == null)
            {
                return NotFound();
            }

            ViewBag.LocationTypes = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.LocationTypes.OrderBy(lt => lt.Name).ToListAsync(), "TypeId", "Name");
            ViewBag.Page = page;
            return View(location);
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error loading location: {ex.Message}";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("LocationId,TypeId,Name,Description")] Location location, int? page)
    {
        if (id != location.LocationId)
        {
            return NotFound();
        }

        try
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(location);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Location updated successfully.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LocationExists(location.LocationId))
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
            TempData["ErrorMessage"] = $"Error updating location: {ex.Message}";
        }

        ViewBag.LocationTypes = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.LocationTypes.OrderBy(lt => lt.Name).ToListAsync(), "TypeId", "Name");
        ViewBag.Page = page;
        return View(location);
    }

    public async Task<IActionResult> Delete(int? id, int? page)
    {
        if (id == null)
        {
            return NotFound();
        }

        try
        {
            var location = await _context.Locations
                .Include(l => l.LocationType)
                .FirstOrDefaultAsync(m => m.LocationId == id);

            if (location == null)
            {
                return NotFound();
            }

            ViewBag.Page = page;
            return View(location);
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error loading location: {ex.Message}";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, int? page)
    {
        try
        {
            var location = await _context.Locations.FindAsync(id);
            if (location != null)
            {
                _context.Locations.Remove(location);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Location deleted successfully.";
            }

            if (page.HasValue)
            {
                return RedirectToAction(nameof(Index), new { page = page.Value });
            }
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error deleting location: {ex.Message}";
            return RedirectToAction(nameof(Index));
        }
    }

    private bool LocationExists(int id)
    {
        return _context.Locations.Any(e => e.LocationId == id);
    }
}

