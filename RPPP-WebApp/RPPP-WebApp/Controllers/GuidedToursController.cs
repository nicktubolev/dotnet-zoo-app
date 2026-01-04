using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RPPP_WebApp.Models;

namespace RPPP_WebApp.Controllers;

public class GuidedToursController : Controller
{
    private readonly ZooDbContext _context;

    public GuidedToursController(ZooDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int page = 1, int pageSize = 10, string sort = "DateScheduled", string sortDirection = "desc")
    {
        try
        {
            var query = _context.GuidedTours
                .Include(gt => gt.GuideEmployee)
                .AsQueryable();

            if (sortDirection == "desc")
            {
                query = sort switch
                {
                    "Name" => query.OrderByDescending(gt => gt.Name),
                    "DateScheduled" => query.OrderByDescending(gt => gt.DateScheduled),
                    "Guide" => query.OrderByDescending(gt => gt.GuideEmployee != null ? gt.GuideEmployee.LastName : ""),
                    "DurationMinutes" => query.OrderByDescending(gt => gt.DurationMinutes),
                    "VisitorsCount" => query.OrderByDescending(gt => gt.VisitorsCount),
                    _ => query.OrderByDescending(gt => gt.DateScheduled)
                };
            }
            else
            {
                query = sort switch
                {
                    "Name" => query.OrderBy(gt => gt.Name),
                    "DateScheduled" => query.OrderBy(gt => gt.DateScheduled),
                    "Guide" => query.OrderBy(gt => gt.GuideEmployee != null ? gt.GuideEmployee.LastName : ""),
                    "DurationMinutes" => query.OrderBy(gt => gt.DurationMinutes),
                    "VisitorsCount" => query.OrderBy(gt => gt.VisitorsCount),
                    _ => query.OrderBy(gt => gt.DateScheduled)
                };
            }

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var tours = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.PageSize = pageSize;
            ViewBag.Sort = sort;
            ViewBag.SortDirection = sortDirection;
            ViewBag.TotalCount = totalCount;

            return View(tours);
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error loading guided tours: {ex.Message}";
            return View(new List<GuidedTour>());
        }
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.Employees = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Employees.OrderBy(e => e.LastName).ThenBy(e => e.FirstName).ToListAsync(), "UserId", "LastName");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("GuideId,Name,DateScheduled,DurationMinutes,VisitorsCount,Notes")] GuidedTour tour)
    {
        try
        {
            if (ModelState.IsValid)
            {
                _context.Add(tour);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Guided tour created successfully.";
                return RedirectToAction(nameof(Index));
            }
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error creating guided tour: {ex.Message}";
        }

        ViewBag.Employees = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Employees.OrderBy(e => e.LastName).ThenBy(e => e.FirstName).ToListAsync(), "UserId", "LastName");
        return View(tour);
    }

    public async Task<IActionResult> Edit(int? id, int? page)
    {
        if (id == null)
        {
            return NotFound();
        }

        try
        {
            var tour = await _context.GuidedTours.FindAsync(id);
            if (tour == null)
            {
                return NotFound();
            }

            ViewBag.Employees = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Employees.OrderBy(e => e.LastName).ThenBy(e => e.FirstName).ToListAsync(), "UserId", "LastName");
            ViewBag.Page = page;
            return View(tour);
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error loading guided tour: {ex.Message}";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("TourId,GuideId,Name,DateScheduled,DurationMinutes,VisitorsCount,Notes")] GuidedTour tour, int? page)
    {
        if (id != tour.TourId)
        {
            return NotFound();
        }

        try
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tour);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Guided tour updated successfully.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GuidedTourExists(tour.TourId))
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
            TempData["ErrorMessage"] = $"Error updating guided tour: {ex.Message}";
        }

        ViewBag.Employees = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Employees.OrderBy(e => e.LastName).ThenBy(e => e.FirstName).ToListAsync(), "UserId", "LastName");
        ViewBag.Page = page;
        return View(tour);
    }

    public async Task<IActionResult> Delete(int? id, int? page)
    {
        if (id == null)
        {
            return NotFound();
        }

        try
        {
            var tour = await _context.GuidedTours
                .Include(gt => gt.GuideEmployee)
                .FirstOrDefaultAsync(m => m.TourId == id);

            if (tour == null)
            {
                return NotFound();
            }

            ViewBag.Page = page;
            return View(tour);
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error loading guided tour: {ex.Message}";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, int? page)
    {
        try
        {
            var tour = await _context.GuidedTours.FindAsync(id);
            if (tour != null)
            {
                _context.GuidedTours.Remove(tour);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Guided tour deleted successfully.";
            }

            if (page.HasValue)
            {
                return RedirectToAction(nameof(Index), new { page = page.Value });
            }
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error deleting guided tour: {ex.Message}";
            return RedirectToAction(nameof(Index));
        }
    }

    private bool GuidedTourExists(int id)
    {
        return _context.GuidedTours.Any(e => e.TourId == id);
    }
}

